using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class InterfaceTests
{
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
        var simType = Type.GetType("BacteriaSim, Assembly-CSharp", true);
        var configType = Type.GetType("BalanceConfig, Assembly-CSharp", true);
        var config = customConfig ? ScriptableObject.CreateInstance(configType) : Resources.Load("Simulation/BalanceConfig", configType);
        Assert.IsNotNull(config);
        if (customConfig)
        {
            configType.GetField("baseMaintenanceCost").SetValue(config, 3.7f);
            configType.GetField("kAttack").SetValue(config, 0.3f);
            configType.GetField("kDefense").SetValue(config, 0.2f);
            configType.GetField("globalEnergyCapacityMultiplier").SetValue(config, 1.8f);
        }
        const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
        const BindingFlags publicInstance = BindingFlags.Instance | BindingFlags.Public;
        const BindingFlags constants = BindingFlags.Static | BindingFlags.NonPublic;
        float Config(string name) => (float)configType.GetField(name).GetValue(config);
        float Stat(string name) => (float)simType.GetField(name, constants).GetRawConstantValue();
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
            var sim = host.AddComponent(simType);
            simType.GetField("balanceConfig", instance).SetValue(sim, config);
            var calculateCost = Delegate.CreateDelegate(typeof(Func<bool, float, float, float, float>), sim,
                simType.GetMethod("PreviewMaintenanceCost", instance));
            menuType.GetMethod("BindEnergyPreview", publicInstance).Invoke(menu, new object[] { calculateCost });
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1)
                {
                    void Set(string name, float value) => menuType.GetProperty(name, publicInstance).SetValue(menu, value);
                    Set("PlayerSpeed", 3.3f);
                    Set("PlayerSearchRadius", 4f);
                    Set("PlayerEnergyCapacity", 64f);
                    Set("EnemySpeed", 1.4f);
                    Set("EnemySearchRadius", 8f);
                    Set("EnemyEnergyCapacity", 144f);
                    Invoke("RefreshCostTexts");
                }
                foreach (string team in new[] { "Player", "Enemy" })
                {
                    float Value(string suffix) => (float)menuType.GetProperty(team + suffix, publicInstance).GetValue(menu);
                    string prefix = team == "Player" ? "player" : "enemy";
                    float expected = BacteriaEnergySystem.MaintenanceCost(Value("Speed"), Value("SearchRadius"),
                        Stat(prefix + "Attack"), Stat(prefix + "Defense"),
                        Value("EnergyCapacity") * Config("globalEnergyCapacityMultiplier"),
                        Config("baseMaintenanceCost"), Config("kAttack"), Config("kDefense"));
                    var label = Get(prefix + "CostText");
                    string text = (string)label.GetType().GetProperty("text").GetValue(label);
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
            var canvas = (GameObject)Get("canvasGo");
            var panel = (GameObject)Get("startPanel");
            var start = ((Component)Get("startButton")).GetComponent<RectTransform>();
            foreach (string tab in new[] { "playerPanel", "enemyPanel", "worldPanel" })
            {
                var selected = (GameObject)Get(tab);
                Invoke("ShowTab", selected);
                Canvas.ForceUpdateCanvases();
                Assert.IsTrue(selected.activeSelf);
                Assert.GreaterOrEqual(start.rect.width, 340f);
                Assert.IsTrue(panel.GetComponent<RectTransform>().rect.Contains(panel.transform.InverseTransformPoint(start.position)));
            }
            Assert.IsNotNull(canvas.transform.Find("CulturePreview"));
        }
        finally
        {
            Object.DestroyImmediate((GameObject)Get("canvasGo"));
            Object.DestroyImmediate(host);
        }
    }
}
