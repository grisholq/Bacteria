using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SimulationPlaybackTests
{
    GameObject root;
    float scale, step;

    [SetUp]
    public void Setup()
    {
        root = new GameObject("HUD", typeof(RectTransform));
        scale = Time.timeScale;
        step = Time.fixedDeltaTime;
    }

    [TearDown]
    public void Cleanup()
    {
        Time.timeScale = scale;
        UnityEngine.Object.DestroyImmediate(root);
    }

    static Type Runtime(string name) => Type.GetType(name + ", Assembly-CSharp", true);

    [Test]
    public void BenchmarkOnlyOffersWholeSpeedsAndDefersChangesUntilRestart()
    {
        var type = Runtime("BacteriaSimulationSpeedSystem");
        var system = Activator.CreateInstance(type, new object[] { root.transform });
        type.GetMethod("SetBenchmarkSpeed").Invoke(system, new object[] { 2 });
        type.GetMethod("ApplyToTimeScale").Invoke(system, null);
        var buttons = root.GetComponentsInChildren<Button>();
        Assert.AreEqual(3, buttons.Length);
        Assert.AreEqual(2, Time.timeScale);
        buttons[2].onClick.Invoke();
        Assert.AreEqual(3f, type.GetProperty("Multiplier").GetValue(system));
        Assert.AreEqual(2, Time.timeScale);
        type.GetMethod("Reset").Invoke(system, null);
        Assert.AreEqual(6, root.GetComponentsInChildren<Button>().Length);
        Assert.AreEqual(1, Time.timeScale);
    }

    [TestCase(608)]
    [TestCase(1920)]
    public void ToolbarFitsAndSelectsOneIcon(int width)
    {
        var canvas = (RectTransform)root.transform;
        canvas.sizeDelta = new Vector2(width, 1080);
        var speed = Activator.CreateInstance(Runtime("BacteriaSimulationSpeedSystem"), new object[] { canvas });
        var row = (RectTransform)canvas.Find("SimulationSpeedButtons");
        LayoutRebuilder.ForceRebuildLayoutImmediate(row);
        if (width == 608) Assert.Greater(row.anchoredPosition.y, 464);
        else Assert.Less(row.anchoredPosition.y, 100);
        var buttons = row.GetComponentsInChildren<Button>();
        Assert.AreEqual(6, buttons.Length);
        Assert.AreEqual("PauseButton", buttons[0].name);
        float left = canvas.rect.xMin;
        var sprites = new System.Collections.Generic.HashSet<Sprite>();
        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(canvas, button.transform);
            Assert.GreaterOrEqual(bounds.min.x, left);
            Assert.LessOrEqual(bounds.max.x, canvas.rect.xMax);
            left = bounds.max.x;
            Assert.AreNotEqual(Navigation.Mode.None, button.navigation.mode);
            var icon = button.transform.Find("Icon").GetComponent<Image>();
            Assert.IsNotNull(icon.sprite);
            Assert.IsTrue(sprites.Add(icon.sprite));
            var label = button.GetComponentInChildren<Text>(true);
            Assert.IsFalse(label.gameObject.activeSelf);
            ExecuteEvents.Execute(button.gameObject, new BaseEventData(null), ExecuteEvents.selectHandler);
            Assert.IsTrue(label.gameObject.activeSelf);
            Assert.AreEqual(i == 0 ? "Пауза" : BacteriaSimulationSpeedState.Labels[i-1], label.text);
            ExecuteEvents.Execute(button.gameObject, new BaseEventData(null), ExecuteEvents.deselectHandler);
            Assert.IsFalse(label.gameObject.activeSelf);
            button.onClick.Invoke();
            Assert.AreEqual(i == 0 ? 0f : BacteriaSimulationSpeedState.Multipliers[i-1], Time.timeScale);
            Assert.AreEqual(step, Time.fixedDeltaTime);
            for (int j = 0; j < buttons.Length; j++)
                Assert.AreEqual(j == i, buttons[j].transform.Find("Active").gameObject.activeSelf);
        }
        buttons[0].onClick.Invoke();
        buttons[0].onClick.Invoke();
        Assert.AreEqual(3, Time.timeScale);
        speed.GetType().GetMethod("Reset").Invoke(speed, null);
        Assert.AreEqual(1, Time.timeScale);
    }

    [Test]
    public void WaveFollowsRenderedCellAndSurvivesFirstLongFrame()
    {
        var cell = Activator.CreateInstance(Runtime("Bacterium"));
        var body = new GameObject("Body");
        body.transform.SetParent(root.transform);
        body.transform.position = new Vector3(2, 4, 0);
        cell.GetType().GetField("go").SetValue(cell, body);
        Type type = Runtime("CellEffects");
        using var effects = (IDisposable)Activator.CreateInstance(type, root.transform, null, Array.Empty<Sprite>());
        type.GetMethod("Mature").Invoke(effects, new[] { cell });
        var wave = root.GetComponentInChildren<SpriteRenderer>();
        void Frame(float dt) => type.GetMethod("Tick").Invoke(effects, new object[] { dt });
        Frame(0.3f);
        Assert.AreEqual(body.transform.position, wave.transform.position);
        Assert.AreEqual(1f, wave.color.a);
        body.transform.position = Vector3.right;
        Frame(0.005f);
        Assert.AreEqual(Vector3.right, wave.transform.position);
        var alpha = wave.color.a;
        Assert.Less(alpha, 1f);
        Frame(0f);
        Assert.AreEqual(alpha, wave.color.a);
        Frame(0.58f);
        Assert.IsFalse(wave.enabled);
        type.GetMethod("Mature").Invoke(effects, new[] { cell });
        type.GetMethod("Clear").Invoke(effects, null);
        Assert.IsFalse(wave.enabled);
    }
}
