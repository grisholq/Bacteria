using UnityEngine;
using UnityEngine.UI;

/// <summary>Live comparison using the same sprites and settings as the simulation.</summary>
public sealed class CulturePreview
{
    private readonly RectTransform root;
    private readonly Image[] cells = new Image[2];
    private readonly Image[] cores = new Image[2];
    private readonly Image[] menuCells = new Image[2];
    private readonly Text[] counts = new Text[2];
    private readonly RectTransform[,] bars = new RectTransform[2, 4];
    private readonly Text[,] values = new Text[2, 4];
    private readonly float[] phases = { 0f, 2f };
    private readonly StartScreen menu;
    private bool dirty = true;

    public CulturePreview(Transform parent, StartScreen menu)
    {
        this.menu = menu;
        root = new GameObject("CulturePreview", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(parent, false);
        root.sizeDelta = new Vector2(480, 840);
        root.anchoredPosition = new Vector2(-455, 0);
        Label("Эволюция бактерий", 40, 0, 362, 480, Color.white);
        string[] names = { "Скорость", "Запас энергии", "Радиус поиска", "Рождение в секунду" };
        for (int j = 0; j < 4; j++)
            Label(names[j], 18, 0, -43 - 91 * j, 240, VisualTokens.UiPaper);
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? -119 : 119;
            Color color = i == 0 ? VisualTokens.Ally : VisualTokens.Rival;
            cells[i] = Picture(root, "Cell", Color.white, x, 200, 232, 232);
            cores[i] = Picture(cells[i].transform, "Nucleus", Color.Lerp(color, Color.white, 0.6f), 0, 0, 120, 120);
            counts[i] = Label("", 21, x, 55, 230, color);
            for (int j = 0; j < 4; j++)
            {
                float y = -43 - 91 * j;
                values[i,j] = Label("", 20, x * 1.6f, y, 100, color);
                Image track = Picture(root, "Track", new Color(0.18f, 0.28f, 0.36f), x, y - 30, 218, 7);
                var fill = Picture(track.transform, "Value", color, 0, 0, 0, 7).rectTransform;
                fill.anchorMin = fill.anchorMax = fill.pivot = new Vector2(i == 0 ? 1 : 0, 0.5f);
                fill.anchoredPosition = Vector2.zero;
                bars[i,j] = fill;
            }
        }
    }

    private static Image Picture(Transform parent, string name, Color color, float x, float y, float w, float h)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.rectTransform.sizeDelta = new Vector2(w, h);
        image.rectTransform.anchoredPosition = new Vector2(x, y);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private Text Label(string text, int size, float x, float y, float w, Color color)
    {
        var label = UiFactory.CreateLabel(root, text, size, FontStyle.Bold, color, TextAnchor.MiddleCenter, "Caption", false);
        label.rectTransform.sizeDelta = new Vector2(w, 56);
        label.rectTransform.anchoredPosition = new Vector2(x, y);
        return label;
    }

    public void SetVisible(bool visible) => root.gameObject.SetActive(visible);

    public void CreateMenuCells(Transform parent)
    {
        for (int i = 0; i < menuCells.Length; i++)
        {
            menuCells[i] = Object.Instantiate(cells[i], parent, false);
            menuCells[i].rectTransform.localScale = Vector3.one * (i == 0 ? 1.65f : 1.3f);
        }
        TickMenu(0);
    }

    public void TickMenu(float time)
    {
        for (int i = 0; i < menuCells.Length; i++)
        {
            var body = menuCells[i].rectTransform;
            float t = time * .38f + i * 2.4f;
            body.anchoredPosition = new Vector2((i == 0 ? -510 : 510) + 32 * Mathf.Cos(t),
                (i == 0 ? -144 : 336) + 40 * Mathf.Sin(t));
            body.localRotation = Quaternion.Euler(0, 0, 18 * Mathf.Sin(t * .7f));
        }
    }

    public void Bind(SimulationWorldFactory world)
    {
        cells[0].sprite = world.CellSprites["player"];
        cells[1].sprite = world.CellSprites["enemy"];
        cores[0].sprite = cores[1].sprite = world.CoreSprite;
        for (int i = 0; i < menuCells.Length; i++)
        {
            menuCells[i].sprite = cells[i].sprite;
            menuCells[i].transform.Find("Nucleus").GetComponent<Image>().sprite = world.CoreSprite;
        }
    }

    public void Invalidate() => dirty = true;

    public void Tick(float dt)
    {
        for (int i = 0; i < 2; i++)
        {
            bool ally = i == 0;
            float speed = ally ? menu.PlayerSpeed : menu.EnemySpeed;
            float energy = ally ? menu.PlayerEnergyCapacity : menu.EnemyEnergyCapacity;
            float search = ally ? menu.PlayerSearchRadius : menu.EnemySearchRadius;
            float division = ally ? menu.PlayerDivisionChance : menu.EnemyDivisionChance;
            if (dirty)
            {
                counts[i].text = ally ? $"Игрок   × {menu.PlayerStartCount}" : $"Враг   × {menu.EnemyStartCount}";
                values[i,0].text = speed.ToString("F1");
                values[i,1].text = energy.ToString("F0");
                values[i,2].text = search.ToString("F1");
                values[i,3].text = $"{division:F1}%";
            }
            float blend = 1 - Mathf.Exp(-12 * dt);
            Animate(bars[i,0], speed / SettingsStore.MaxBacteriaSpeed, blend);
            Animate(bars[i,1], energy / SettingsStore.MaxBacteriaEnergy, blend);
            Animate(bars[i,2], search / SettingsStore.MaxBacteriaSearch, blend);
            Animate(bars[i,3], division / SettingsStore.MaxDivisionChance, blend);
            float t = phases[i] += dt * (0.8f + speed * 0.22f);
            var body = cells[i].rectTransform;
            body.anchoredPosition = new Vector2((ally ? -119 : 119) + 8 * Mathf.Cos(t), 200 + 12 * Mathf.Sin(t));
            float pulse = 1 + 0.045f * Mathf.Sin(2 * t);
            body.localScale = new Vector3(pulse, pulse, 1);
            cores[i].rectTransform.anchoredPosition = new Vector2(10 * Mathf.Cos(t), 8 * Mathf.Sin(t));
            cores[i].rectTransform.localScale = Vector3.one * (0.9f + 0.37f * energy / SettingsStore.MaxBacteriaEnergy);
        }
        dirty = false;
    }

    private static void Animate(RectTransform fill, float amount, float blend)
    {
        fill.sizeDelta = new Vector2(Mathf.Lerp(fill.sizeDelta.x, 218f * Mathf.Clamp01(amount), blend), 7);
    }
}
