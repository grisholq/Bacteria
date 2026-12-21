using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class InterfaceTests
{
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
