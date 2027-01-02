using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class InterfaceTests
{
    [Test]
    public void MainMenuKeepsCustomSettingsAndRestartsInSetup()
    {
        var type = Type.GetType("StartScreen, Assembly-CSharp", true);
        var host = new GameObject("Menu test");
        var menu = host.AddComponent(type);
        var previousTime = Time.timeScale;
        var events = UnityEngine.EventSystems.EventSystem.current;
        GameObject canvas = null;
        try
        {
            const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
            type.GetMethod("Awake", flags).Invoke(menu, null);
            canvas = (GameObject)type.GetProperty("MenuCanvas").GetValue(menu);
            var home = canvas.transform.Find("MainMenu");
            Assert.IsNotNull(home);
            var panel = canvas.transform.Find("StartPanel");
            var preview = canvas.transform.Find("CulturePreview");
            var actions = canvas.GetComponentsInChildren<UnityEngine.UI.Button>();
            CollectionAssert.AreEqual(new[] { "Кампания", "Своя симуляция", "" },
                actions.Select(b => b.GetComponentInChildren<UnityEngine.UI.Text>().text));
            Assert.AreEqual("PerformanceButton", actions[2].name);
            Assert.IsNotNull(actions[2].transform.Find("Icon"));
            Assert.IsFalse(actions[0].interactable);
            Assert.IsFalse(panel.gameObject.activeSelf || preview.gameObject.activeSelf);
            Assert.AreEqual(0, Time.timeScale);
            actions[1].onClick.Invoke();
            Assert.IsFalse(home.gameObject.activeSelf);
            Assert.IsTrue(panel.gameObject.activeSelf && preview.gameObject.activeSelf);
            var slider = (UnityEngine.UI.Slider)type.GetField("foodSpawnRateSlider", flags).GetValue(menu);
            float value = slider.value == slider.maxValue ? slider.minValue : slider.maxValue;
            slider.value = value;
            panel.GetComponentsInChildren<UnityEngine.UI.Button>().Single(b => b.name == "BackButton").onClick.Invoke();
            Assert.IsTrue(home.gameObject.activeSelf);
            Assert.IsFalse(panel.gameObject.activeSelf);
            actions[1].onClick.Invoke();
            Assert.AreEqual(value, slider.value);
            Assert.IsFalse((bool)type.GetProperty("IsDone").GetValue(menu));
            type.GetMethod("StartBenchmark").Invoke(menu, new object[] { 1 });
            Assert.IsFalse(canvas.activeSelf);
            type.GetMethod("ResetForRestart").Invoke(menu, null);
            Assert.IsFalse(panel.gameObject.activeInHierarchy);
            Assert.IsTrue(home.gameObject.activeInHierarchy);
        }
        finally
        {
            Time.timeScale = previousTime;
            Object.DestroyImmediate(canvas);
            Object.DestroyImmediate(host);
            if (!events && UnityEngine.EventSystems.EventSystem.current)
                Object.DestroyImmediate(UnityEngine.EventSystems.EventSystem.current.gameObject);
        }
    }

    static BenchmarkResult HistorySample(string version, double fps, string conditions = "PC", long ticks = 0)
    {
        var r = new BenchmarkResult { version = version, conditions = conditions, checkpoints = new[] { "a", "b", "c" },
            values = new double[BenchmarkResult.Labels.Length], utcTicks = ticks };
        r.values[0] = fps;
        r.values[5] = 1000 / fps;
        return r;
    }

    static void ShowHistory(object menu, int speed, Func<int, BenchmarkHistory> load)
    {
        Type.GetType("BenchmarkResultsView, Assembly-CSharp", true).GetMethod("ShowHistory")
            .Invoke(null, new object[] { menu, speed, load, null, null });
        Canvas.ForceUpdateCanvases();
    }

    static string[] HistoryTexts() =>
        Array.ConvertAll(GameObject.Find("BenchmarkHistory").GetComponentsInChildren<UnityEngine.UI.Text>(), t => t.text);

    [Test]
    public void HistoryShowsTenRowsDetailAndSpeedSwitch()
    {
        var host = new GameObject("History test");
        var menu = host.AddComponent(Type.GetType("StartScreen, Assembly-CSharp", true));
        var ticks = new DateTime(2026, 12, 26, 10, 30, 0, DateTimeKind.Utc).Ticks;
        var history = new BenchmarkHistory();
        for (int i = 1; i <= 11; i++) history.Push(HistorySample("v" + i, 100 + i * 10, ticks: ticks));
        try
        {
            ShowHistory(menu, 2, s => s == 2 ? history : new BenchmarkHistory());
            var root = GameObject.Find("BenchmarkHistory");
            Assert.IsNotNull(root);
            var text = HistoryTexts();
            CollectionAssert.Contains(text, "История замеров");
            Assert.That(text, Has.Some.Contains("v11"));
            Assert.IsTrue(Array.Exists(text, s => s.StartsWith("+5.00")), "detail percent vs previous run");
            CollectionAssert.Contains(text, "Вернуться в меню");
            Assert.IsNotNull(root.transform.Find("Panel/HistoryRows/Content/HistoryRow9"));
            Assert.IsNull(root.transform.Find("Panel/HistoryRows/Content/HistoryRow10"));
            Assert.AreEqual(10, root.transform.Find("Panel/HistoryRows/Content").childCount);
            var rows = root.transform.Find("Panel/HistoryRows/Content");
            string Title(int index) => rows.GetChild(index).Find("RowText").GetComponent<UnityEngine.UI.Text>().text;
            string title = Title(0);
            StringAssert.Contains("26.12.26 ", title);
            StringAssert.EndsWith(" · v11", title);
            Assert.AreNotEqual(title.Split(' ')[0], Title(1).Split(' ')[0]);
            foreach (var label in rows.GetComponentsInChildren<UnityEngine.UI.Text>())
                StringAssert.DoesNotContain("FPS", label.text);

            var row1 = root.transform.Find("Panel/HistoryRows/Content/HistoryRow1").GetComponent<UnityEngine.UI.Button>();
            row1.onClick.Invoke();
            Canvas.ForceUpdateCanvases();
            text = HistoryTexts();
            Assert.That(text, Has.Some.Contains("v10"));
            Assert.That(text, Has.Some.Contains("26.12.26 "));

            root.transform.Find("Panel/HistorySpeed1").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Canvas.ForceUpdateCanvases();
            CollectionAssert.Contains(HistoryTexts(), "На этой скорости ещё нет замеров");

            root.transform.Find("Panel/HistorySpeed2").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Canvas.ForceUpdateCanvases();
            Assert.IsNotNull(root.transform.Find("Panel/HistoryRows/Content/HistoryRow0"));
            Assert.AreEqual(title, Title(0));

            Assert.IsFalse((bool)Type.GetType("StartScreen, Assembly-CSharp", true).GetProperty("IsVisible").GetValue(menu));
            root.transform.Find("Panel/Close").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.IsTrue((bool)Type.GetType("StartScreen, Assembly-CSharp", true).GetProperty("IsVisible").GetValue(menu));
        }
        finally
        {
            Object.DestroyImmediate(GameObject.Find("BenchmarkHistory"));
            Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void HistoryComparisonSelectionAcrossSpeeds()
    {
        var host = new GameObject("Selection test");
        var menu = host.AddComponent(Type.GetType("StartScreen, Assembly-CSharp", true));
        var history = new BenchmarkHistory();
        for (int i = 5; i >= 0; i--) history.Push(HistorySample("1", 100 + i * 10, ticks: DateTime.Today.Ticks + i));
        var other = new BenchmarkHistory();
        other.Push(HistorySample("2", 220));
        try
        {
            ShowHistory(menu, 1, speed => speed == 1 ? history : other);
            var panel = GameObject.Find("BenchmarkHistory").transform.Find("Panel");
            UnityEngine.UI.Button Row(int i) => panel.Find("HistoryRows/Content/HistoryRow" + i).GetComponent<UnityEngine.UI.Button>();
            void Click(string name) => GameObject.Find(name).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Color Header(int i) => GameObject.Find("RemoveRun" + i).GetComponent<UnityEngine.UI.Button>().colors.normalColor;
            var neutral = Row(1).colors.normalColor;
            var first = Row(0).colors.normalColor;
            Assert.AreNotEqual(neutral, first);
            Row(1).onClick.Invoke();
            var second = Row(1).colors.normalColor;
            Assert.AreNotEqual(first, second);
            Assert.AreEqual(first, Header(0));
            Assert.AreEqual(second, Header(1));
            CollectionAssert.Contains(HistoryTexts(), "Выбрано 2 из 5");
            CollectionAssert.Contains(HistoryTexts(), "+10.00%");
            foreach (var metric in BenchmarkResult.Labels) CollectionAssert.Contains(HistoryTexts(), metric);
            Click("HistorySpeed2");
            Row(0).onClick.Invoke();
            CollectionAssert.Contains(HistoryTexts(), "Выбрано 3 из 5");
            Click("HistorySpeed1");
            Row(2).onClick.Invoke();
            Row(3).onClick.Invoke();
            CollectionAssert.Contains(HistoryTexts(), "Выбрано 5 из 5");
            Assert.IsFalse(Row(4).interactable);
            CollectionAssert.AllItemsAreUnique(new[] { Header(0), Header(1), Header(2), Header(3), Header(4), neutral });
            Assert.AreEqual(second, Row(1).colors.normalColor);
            Click("RemoveRun0");
            Assert.AreEqual(second, Header(0));
            Assert.AreEqual(neutral, Row(0).colors.normalColor);
            Assert.IsTrue(Row(4).interactable);
            CollectionAssert.Contains(HistoryTexts(), "+100.00%");
            Click("HistoryReset");
            Assert.AreEqual(neutral, Row(1).colors.normalColor);
            CollectionAssert.Contains(HistoryTexts(), "Выбрано 0 из 5");
            Row(3).onClick.Invoke();
            CollectionAssert.Contains(HistoryTexts(), "К пред.");
        }
        finally
        {
            Object.DestroyImmediate(GameObject.Find("BenchmarkHistory"));
            Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void HistoryComparisonWarningsAndScrolling()
    {
        var host = new GameObject("Table test");
        var menu = host.AddComponent(Type.GetType("StartScreen, Assembly-CSharp", true));
        var history = new BenchmarkHistory();
        for (int i = 4; i >= 0; i--)
        {
            var run = HistorySample("1", 100 + i * 10, i == 2 ? "other" : "PC", DateTime.Today.Ticks + i);
            run.values[9] = 20 + i;
            run.values[8] = i == 0 ? 0.001 : 123456789.123;
            if (i == 1) run.allocationSource = "other";
            if (i == 3) run.checkpoints[1] = "different";
            if (i == 4) run.values[9] = -1;
            history.Push(run);
        }
        try
        {
            ShowHistory(menu, 1, _ => history);
            for (int i = 1; i <= 4; i++)
                GameObject.Find("HistoryRow" + i).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            var text = HistoryTexts();
            Assert.That(text, Has.Some.Contains("Разные условия теста"));
            Assert.That(text, Has.Some.Contains("Мир отличается на шаге 500"));
            CollectionAssert.DoesNotContain(text, "+20.00%");
            CollectionAssert.DoesNotContain(text, "+30.00%");
            CollectionAssert.DoesNotContain(text, "+5.00%");
            CollectionAssert.Contains(text, "+40.00%");
            var scroll = GameObject.Find("ComparisonColumns").GetComponent<UnityEngine.UI.ScrollRect>();
            scroll.viewport.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 320);
            Canvas.ForceUpdateCanvases();
            scroll.horizontalNormalizedPosition = 1;
            var last = GameObject.Find("RemoveRun4").GetComponent<RectTransform>();
            Assert.IsTrue(scroll.viewport.rect.Contains(scroll.viewport.InverseTransformPoint(last.TransformPoint(last.rect.center))));
            scroll.horizontalNormalizedPosition = 0;
            foreach (var handler in last.GetComponents<UnityEngine.EventSystems.ISelectHandler>())
                handler.OnSelect(new UnityEngine.EventSystems.BaseEventData(null));
            Assert.IsTrue(scroll.viewport.rect.Contains(scroll.viewport.InverseTransformPoint(last.TransformPoint(last.rect.center))));
            var labels = scroll.content.GetComponentsInChildren<UnityEngine.UI.Text>();
            var fps = Array.Find(labels, label => label.text == "+10.00%");
            var frame = Array.Find(labels, label => label.text == "-9.09%");
            Assert.AreEqual(fps.color, frame.color);
            Assert.AreNotEqual(Color.white, fps.color);
            Assert.IsFalse(Array.Exists(labels, label => label.text.Contains("Infinity") || label.text.Contains("NaN")));
            foreach (var label in labels)
                if (label.text.EndsWith("%"))
                    Assert.LessOrEqual(label.preferredWidth, label.rectTransform.rect.width, label.text);
        }
        finally
        {
            Object.DestroyImmediate(GameObject.Find("BenchmarkHistory"));
            Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void HistoryDetailShowsIncompatibleWarningAndDashes()
    {
        var host = new GameObject("History warning test");
        var menu = host.AddComponent(Type.GetType("StartScreen, Assembly-CSharp", true));
        var history = new BenchmarkHistory();
        history.Push(HistorySample("1", 80));
        var current = HistorySample("2", 100, "other");
        history.Push(current);
        try
        {
            ShowHistory(menu, 3, s => history);
            var text = HistoryTexts();
            CollectionAssert.Contains(text, "Разные условия теста");
            Assert.IsTrue(Array.Exists(text, s => s == "—"), "percent with missing base shows dash");
            CollectionAssert.Contains(text, "Вернуться в меню");
        }
        finally
        {
            Object.DestroyImmediate(GameObject.Find("BenchmarkHistory"));
            Object.DestroyImmediate(host);
        }
    }

    [TestCase("StartScreen", "CreateUI", "canvasGo")]
    [TestCase("BacteriaSim", "CreateGameHUD", "hudCanvasGo")]
    public void VersionLabelFitsInsideCanvas(string screen, string create, string field)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var type = Type.GetType(screen + ", Assembly-CSharp", true);
        var host = new GameObject("Version test");
        host.SetActive(false);
        var view = host.AddComponent(type);
        GameObject CanvasRoot() => (GameObject)type.GetField(field, flags).GetValue(view);
        try
        {
            if (screen == "StartScreen")
                type.GetField("settings", flags).SetValue(view, type.GetMethod("CreateDefaultSettings", flags).Invoke(view, null));
            type.GetMethod(create, flags).Invoke(view, null);
            var canvas = CanvasRoot().GetComponent<RectTransform>();
            var label = (RectTransform)canvas.Find("VersionLabel");
            Assert.IsNotNull(label);
            var corners = new Vector3[4];
            label.GetWorldCorners(corners);
            foreach (var corner in corners)
            {
                var point = canvas.InverseTransformPoint(corner);
                Assert.That(point.y, Is.InRange(canvas.rect.yMin, canvas.rect.yMax));
                Assert.That(point.x, Is.InRange(canvas.rect.xMin, canvas.rect.xMax));
            }
        }
        finally
        {
            Object.DestroyImmediate(CanvasRoot());
            Object.DestroyImmediate(host);
        }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void MenuMaintenanceCostMatchesSimulationForBothTeams(bool customConfig)
    {
        var menuType = Type.GetType("StartScreen, Assembly-CSharp", true);
        var configType = Type.GetType("BalanceConfig, Assembly-CSharp", true);
        var config = customConfig ? ScriptableObject.CreateInstance(configType) : Resources.Load("Simulation/BalanceConfig", configType);
        Assert.IsNotNull(config);
        if (customConfig)
        {
            configType.GetField("baseMaintenanceCost").SetValue(config, 3.7f);
            configType.GetField("globalEnergyCapacityMultiplier").SetValue(config, 1.8f);
        }
        const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
        const BindingFlags publicInstance = BindingFlags.Instance | BindingFlags.Public;
        float Config(string name) => (float)configType.GetField(name).GetValue(config);
        var host = new GameObject("Energy preview test");
        host.SetActive(false);
        var menu = host.AddComponent(menuType);
        object Get(string name) => menuType.GetField(name, instance).GetValue(menu);
        void Invoke(string name) => menuType.GetMethod(name, instance).Invoke(menu, null);
        try
        {
            menuType.GetField("settings", instance).SetValue(menu,
                menuType.GetMethod("CreateDefaultSettings", instance).Invoke(menu, null));
            Invoke("CreateUI");
            Invoke("ApplySettingsToUI");
            menuType.GetMethod("BindEnergyPreview", publicInstance).Invoke(menu, new object[] { config });
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1)
                {
                    void Set(string name, float value) => menuType.GetProperty(name, publicInstance).SetValue(menu, value);
                    Set("PlayerSpeed", 3.3f);
                    Set("PlayerSearchRadius", 4f);
                    Set("PlayerEnergyCapacity", 64f);
                    Set("PlayerDivisionChance", 10f);
                    Set("EnemyDivisionChance", 20f);
                    Set("EnemySpeed", 1.4f);
                    Set("EnemySearchRadius", 8f);
                    Set("EnemyEnergyCapacity", 144f);
                    Invoke("RefreshCostTexts");
                }
                foreach (string team in new[] { "Player", "Enemy" })
                {
                    float Value(string suffix) => (float)menuType.GetProperty(team + suffix, publicInstance).GetValue(menu);
                    float expected = BacteriaEnergySystem.MaintenanceCost(Value("Speed"), Value("SearchRadius"),
                        Value("EnergyCapacity") * Config("globalEnergyCapacityMultiplier"),
                        Config("baseMaintenanceCost"));
                    string prefix = team == "Player" ? "player" : "enemy";
                    var label = Get(prefix + "CostText");
                    string text = (string)label.GetType().GetProperty("text").GetValue(label);
                    float price = Value("EnergyCapacity") * Config("globalEnergyCapacityMultiplier") * Value("DivisionChance") * 0.01f * 0.3f;
                    Assert.That(text, Does.EndWith($"рождение: {price:F1}"), team);
                    Assert.That(text, Does.StartWith($"{expected:F2} / сек"), team);
                }
            }
        }
        finally
        {
            if (Get("canvasGo") is GameObject canvas) Object.DestroyImmediate(canvas);
            Object.DestroyImmediate(host);
            if (customConfig) Object.DestroyImmediate(config);
        }
    }

    [Test]
    public void MenuOpensEachTabAndKeepsStartButtonInsidePanel()
    {
        var type = Type.GetType("StartScreen, Assembly-CSharp", true);
        var host = new GameObject("Menu test");
        var menu = host.AddComponent(type);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        object Get(string name) => type.GetField(name, flags).GetValue(menu);
        void Invoke(string method, params object[] args) => type.GetMethod(method, flags).Invoke(menu, args);
        try
        {
            type.GetField("settings", flags).SetValue(menu, type.GetMethod("CreateDefaultSettings", flags).Invoke(menu, null));
            Invoke("CreateUI");
            Invoke("ApplySettingsToUI");
            foreach (string side in new[] { "player", "enemy" })
            {
                var slider = (UnityEngine.UI.Slider)Get(side + "StartCountSlider");
                var input = (UnityEngine.UI.InputField)Get(side + "StartCountInput");
                Assert.IsTrue(slider.wholeNumbers);
                Assert.AreEqual(1f, slider.minValue);
                Assert.AreEqual(100f, slider.maxValue);
                Assert.AreEqual(3f, slider.value);
                Assert.AreEqual("3", input.text);
                slider.value = 100;
                Assert.AreEqual("100", input.text);
                slider.value = 3;
                var team = (GameObject)Get(side + "Panel");
                var lifetime = team.transform.Find("Row_Предел жизни");
                Assert.IsNotNull(lifetime);
                var limit = lifetime.GetComponentInChildren<UnityEngine.UI.Slider>(true);
                Assert.AreEqual(300, limit.value);
                Assert.AreEqual(10, limit.minValue);
                Assert.AreEqual(3600, limit.maxValue);
                limit.value = side == "player" ? 150 : 600;
                Assert.AreEqual((int)limit.value, type.GetMethod("LifeLimit").Invoke(menu, new object[] { side == "player" ? 0 : 1 }));
                var row = team.transform.Find("Row_Мутации (%)");
                Assert.IsNotNull(row);
                var max = row.GetComponentsInChildren<UnityEngine.UI.Slider>(true).Single();
                var fields = row.GetComponentsInChildren<UnityEngine.UI.InputField>(true);
                Assert.AreEqual(2, fields.Length);
                float Min() => float.Parse(fields[0].text);
                Assert.AreEqual(0f, Min());
                Assert.AreEqual(10f, max.value);
                fields[0].onEndEdit.Invoke("12.34");
                Assert.AreEqual(12.3f, Min(), .001f);
                Assert.AreEqual(Min(), max.value);
                fields[1].onEndEdit.Invoke("2,5");
                Assert.AreEqual(2.5f, max.value);
                Assert.AreEqual(max.value, Min());
                Invoke("ShowTab", team);
                Canvas.ForceUpdateCanvases();
                var area = (RectTransform)max.handleRect.parent;
                void Drag(float from, float to)
                {
                    Vector2 Point(float value) => RectTransformUtility.WorldToScreenPoint(null,
                        area.TransformPoint(new Vector3(area.rect.xMin + area.rect.width * value / max.maxValue, 0)));
                    var e = new UnityEngine.EventSystems.PointerEventData(null) { position = Point(from) };
                    max.OnPointerDown(e);
                    e.position = Point(to);
                    max.OnDrag(e);
                    max.OnPointerUp(e);
                }
                Drag(2.5f, 20);
                Assert.AreEqual(20f, max.value, .01f);
                Assert.AreEqual(2.5f, Min());
                Drag(2.5f, 20);
                Assert.AreEqual(20f, Min(), .01f);
                Drag(20, 4);
                Assert.AreEqual(4f, Min(), .01f);
                Assert.AreEqual(20f, max.value, .01f);
                team.GetComponentsInChildren<UnityEngine.UI.Button>(true)
                    .First(button => button.name == "ResetMutations").onClick.Invoke();
                Assert.AreEqual(0f, Min());
                Assert.AreEqual(10f, max.value);
            }
            var canvas = (GameObject)Get("canvasGo");
            var panel = (GameObject)Get("startPanel");
            var start = ((Component)Get("startButton")).GetComponent<RectTransform>();
            Assert.IsNull(start.parent.Find("BenchmarkButton"));
            Assert.IsNull(panel.transform.Find("HistoryButtonRow"));
            type.GetMethod("ShowMainMenu").Invoke(menu, null);
            var toggle = canvas.transform.Find("MainMenu/PerformanceButton");
            Assert.IsNotNull(toggle);
            var button = toggle.GetComponent<UnityEngine.UI.Button>();
            var popup = toggle.Find("PerformanceMenu");
            Assert.IsFalse(popup.gameObject.activeSelf);
            button.onClick.Invoke();
            Assert.IsTrue(popup.gameObject.activeInHierarchy);
            button.onClick.Invoke();
            Assert.IsFalse(popup.gameObject.activeSelf);
            button.onClick.Invoke();
            var benchmark = popup.Find("BenchmarkButton").GetComponent<UnityEngine.UI.Button>();
            Assert.AreEqual("Запустить тест производительности", benchmark.GetComponentInChildren<UnityEngine.UI.Text>().text);
            var historyButton = popup.Find("HistoryButton").GetComponent<UnityEngine.UI.Button>();
            Assert.AreEqual("История замеров", historyButton.GetComponentInChildren<UnityEngine.UI.Text>().text);
            historyButton.onClick.Invoke();
            Canvas.ForceUpdateCanvases();
            var historyRoot = GameObject.Find("BenchmarkHistory");
            Assert.IsNotNull(historyRoot, "history button opens the history screen");
            CollectionAssert.Contains(Array.ConvertAll(historyRoot.GetComponentsInChildren<UnityEngine.UI.Text>(), t => t.text), "История замеров");
            historyRoot.transform.Find("Panel/Close").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.IsTrue((bool)type.GetProperty("IsVisible").GetValue(menu));
            Object.DestroyImmediate(historyRoot);
            Assert.IsTrue(toggle.gameObject.activeInHierarchy);
            Assert.IsFalse(popup.gameObject.activeSelf);
            type.GetMethod("Show").Invoke(menu, null);
            Assert.IsFalse(toggle.gameObject.activeInHierarchy);
            foreach (string tab in new[] { "playerPanel", "enemyPanel", "worldPanel" })
            {
                var selected = (GameObject)Get(tab);
                Invoke("ShowTab", selected);
                Canvas.ForceUpdateCanvases();
                Assert.IsTrue(selected.activeSelf);
                Assert.GreaterOrEqual(start.rect.width, 340f);
                Assert.IsTrue(panel.GetComponent<RectTransform>().rect.Contains(panel.transform.InverseTransformPoint(start.position)));
                var lastRow = selected.transform.GetChild(selected.transform.childCount - 1).GetComponent<RectTransform>();
                var rowCorners = new Vector3[4];
                lastRow.GetWorldCorners(rowCorners);
                var startCorners = new Vector3[4];
                start.GetWorldCorners(startCorners);
                Assert.GreaterOrEqual(rowCorners[0].y, startCorners[1].y - 0.5f, tab + ": last settings row overlaps the start button row");
            }
            Assert.IsNotNull(canvas.transform.Find("CulturePreview"));
            var original = (SimulationSettings)Get("settings");
            var scale = Time.timeScale;
            try
            {
                type.GetMethod("ShowMainMenu").Invoke(menu, null);
                button.onClick.Invoke();
                var picker = benchmark.transform.Find("BenchmarkSpeeds");
                var hover = benchmark.GetComponent("BenchmarkSpeedPicker");
                Assert.IsFalse(picker.gameObject.activeSelf);
                hover.GetType().GetMethod("OnPointerEnter").Invoke(hover, new object[] { null });
                Assert.IsTrue(picker.gameObject.activeSelf);
                Canvas.ForceUpdateCanvases();
                var corners = new Vector3[4];
                picker.GetComponent<RectTransform>().GetWorldCorners(corners);
                var root = (RectTransform)canvas.transform;
                foreach (var corner in corners) Assert.IsTrue(root.rect.Contains(root.InverseTransformPoint(corner)));
                var benchmarkCorners = new Vector3[4];
                benchmark.GetComponent<RectTransform>().GetWorldCorners(benchmarkCorners);
                Assert.GreaterOrEqual(corners[0].y, benchmarkCorners[1].y - 4f, "speed picker opens above the benchmark button, clear of the history row below");
                hover.GetType().GetMethod("OnPointerExit").Invoke(hover, new object[] { null });
                Assert.IsFalse(picker.gameObject.activeSelf);
                for (int speed = 1; speed <= 3; speed++)
                {
                    if (!popup.gameObject.activeSelf) button.onClick.Invoke();
                    Assert.IsTrue(benchmark.gameObject.activeInHierarchy);
                    benchmark.onClick.Invoke();
                    Assert.IsFalse((bool)type.GetProperty("IsDone").GetValue(menu));
                    hover.GetType().GetMethod("OnPointerExit").Invoke(hover, new object[] { null });
                    Assert.IsTrue(picker.gameObject.activeSelf);
                    var option = picker.Find("Speed" + speed).GetComponent<UnityEngine.UI.Button>();
                    Assert.AreEqual("×" + speed, option.GetComponentInChildren<UnityEngine.UI.Text>().text);
                    option.onClick.Invoke();
                    Assert.IsFalse(picker.gameObject.activeSelf);
                    Assert.AreEqual(speed, type.GetProperty("BenchmarkSpeed").GetValue(menu));
                    Assert.IsTrue((bool)type.GetProperty("IsBenchmark").GetValue(menu));
                    Assert.IsTrue((bool)type.GetProperty("IsDone").GetValue(menu));
                    Assert.AreEqual(50, type.GetProperty("MapSize").GetValue(menu));
                    type.GetMethod("ResetForRestart").Invoke(menu, null);
                    Assert.AreSame(original, Get("settings"));
                    Assert.IsFalse((bool)type.GetProperty("IsBenchmark").GetValue(menu));
                }
            }
            finally { Time.timeScale = scale; }
        }
        finally
        {
            Object.DestroyImmediate((GameObject)Get("canvasGo"));
            Object.DestroyImmediate(host);
        }
    }
}
