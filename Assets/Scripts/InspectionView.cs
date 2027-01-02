using UnityEngine;
using UnityEngine.UI;

/// <summary>Fixed HUD coordinates use the same 1080-high canvas as the other controls.</summary>
public sealed class InspectionView
{
    const int Width = 404;
    static readonly Color Ink = VisualTokens.UiPaper;
    static readonly Color Muted = VisualTokens.UiPaperEdge;
    static readonly Color Purple = new Color(.87f, .72f, 1f);

    public readonly GameObject Panel;
    public readonly Button Divide, Kill, Follow, Fold, Close;
    readonly RectTransform root, cell, food, details, reserve, fatBar, timer;
    readonly Text title, status, age, energyCaption, energy, fatValue, drain, bonus, chance, price, daughter, drop;
    readonly Text speed, radius, foodTitle, foodBody, divideLabel, foldLabel, followLabel;
    readonly Image body, core, glow;
    bool compact;

    public InspectionView(Transform canvas)
    {
        var background = Picture(canvas, "InspectPanel", 24, 0, Width, 440, VisualTokens.Panel);
        background.raycastTarget = true;
        background.sprite = UISprites.Rounded(12);
        background.type = Image.Type.Sliced;
        Panel = background.gameObject;
        root = background.rectTransform;
        root.anchorMin = root.anchorMax = root.pivot = Vector2.zero;
        root.anchoredPosition = new Vector2(24, 24);
        food = Box(root, "Food", 0, 0, Width, 152);
        foodTitle = Label(food, "Title", "", 18, 12, 310, 21, true);
        foodBody = Label(food, "Body", "", 18, 46, 370, 18);
        foodBody.rectTransform.sizeDelta = new Vector2(370, 96);
        foodBody.alignment = TextAnchor.UpperLeft;
        foodBody.horizontalOverflow = HorizontalWrapMode.Wrap;
        cell = Box(root, "Cell", 0, 0, Width, 440);
        glow = Picture(cell, "Glow", 3, -1, 72, 72, Color.white);
        body = Picture(cell, "Body", 13, 9, 52, 52, Color.white);
        core = Picture(cell, "Core", 26, 22, 26, 26, Color.white);
        body.rectTransform.pivot = core.rectTransform.pivot = Vector2.one * .5f;
        body.rectTransform.anchoredPosition = core.rectTransform.anchoredPosition = new Vector2(39, -35);
        title = Label(cell, "Title", "", 74, 10, 154, 19, true);
        status = Label(cell, "Status", "", 74, 35, 94, 16, true);
        age = Label(cell, "Age", "", 170, 42, 216, 15, right: true);
        Follow = Action(cell, "Follow", "Следить", 232, 5, 88, VisualTokens.Surface);
        followLabel = Follow.GetComponentInChildren<Text>();
        Fold = Action(cell, "Fold", "−", 324, 5, 34, VisualTokens.Surface);
        foldLabel = Fold.GetComponentInChildren<Text>();
        Close = Action(root, "Close", "×", 362, 5, 34, VisualTokens.Surface);
        Fold.onClick.AddListener(() => SetCompact(!compact));
        energyCaption = Label(cell, "EnergyCaption", "Энергия", 18, 66, 174, 17, true);
        energy = Value(cell, "Energy", 66);
        reserve = Bar(cell, "Reserve", 96, 9, VisualTokens.Mint);
        var amber = new Color(1f, .78f, .34f);
        Label(cell, "FatCaption", "Жир", 18, 106, 120, 17, true).color = amber;
        fatValue = Value(cell, "Fat", 106);
        fatValue.color = amber;
        fatBar = Bar(cell, "FatReserve", 134, 7, amber);
        details = Box(cell, "Details", 0, 148, Width, 292);
        drain = Label(details, "Drain", "", 18, 0, 201, 14);
        bonus = Label(details, "Bonus", "", 219, 0, 167, 14, true, true);
        bonus.color = Purple;
        timer = Bar(details, "Timer", 28, 3, Purple);
        Section("ХАРАКТЕРИСТИКИ", 34);
        speed = Stat("Скорость", 18, 62);
        radius = Stat("Обзор", 212, 62);
        Section("РОЖДЕНИЕ", 97);
        chance = Row("Chance", "Шанс за секунду", 126);
        price = Row("Price", "Стоимость рождения", 152);
        daughter = Row("Daughter", "Энергия ребёнка", 178);
        drop = Row("Drop", "Энергия еды при смерти", 204);
        Divide = Action(details, "Divide", "Родить", 18, 238, 226, new Color(.12f, .39f, .62f));
        divideLabel = Divide.GetComponentInChildren<Text>();
        Kill = Action(details, "Kill", "Убить", 254, 238, 132, new Color(.61f, .21f, .23f));
        Panel.SetActive(false);
    }

    void Section(string name, int y)
    {
        var caption = Label(details, name, name, 18, y, 166, 14, true);
        caption.color = VisualTokens.Ally;
        Picture(details, "Line", 181, y + 12, 205, 1, VisualTokens.Surface);
    }

    Text Stat(string name, int x, int y)
    {
        Picture(details, "Icon", x, y + 2, 21, 21, VisualTokens.Ally).sprite = UISprites.Stat(name);
        Label(details, "Caption", name, x + 26, y, 87, 16);
        return Label(details, name, "", x + 110, y, 64, 17, true, true);
    }

    Text Row(string name, string caption, int y)
    {
        Label(details, "Caption", caption, 18, y, 242, 17);
        return Value(details, name, y);
    }

    static Text Value(Transform parent, string name, int y) =>
        Label(parent, name, "", 192, y, 194, 17, true, true);

    static RectTransform Box(Transform parent, string name, int x, int y, int w, int h)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        Place(rect, x, y, w, h);
        return rect;
    }

    static void Place(RectTransform rect, int x, int y, int w, int h)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(w, h);
    }

    static Image Picture(Transform parent, string name, int x, int y, int w, int h, Color color)
    {
        var image = Box(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    static RectTransform Bar(Transform parent, string name, int y, int height, Color color)
    {
        var track = Picture(parent, "Track", 18, y, 368, height, VisualTokens.Surface);
        var fill = Picture(track.transform, name, 0, 0, 368, height, color);
        UiFactory.StretchFull(fill.rectTransform);
        return fill.rectTransform;
    }

    static Text Label(Transform parent, string name, string value, int x, int y, int width,
        int size, bool bold = false, bool right = false)
    {
        var label = UiFactory.CreateLabel(parent, value, size, bold ? FontStyle.Bold : FontStyle.Normal,
            bold ? Ink : Muted, right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, name, false);
        Place(label.rectTransform, x, y, width, 26);
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 12;
        label.resizeTextMaxSize = size;
        return label;
    }

    static Button Action(Transform parent, string name, string label, int x, int y, int width, Color color)
    {
        var button = UiFactory.CreateButton(parent, name, label, color, Color.Lerp(color, VisualTokens.Ally, .26f),
            VisualTokens.Surface, new Color(.2f, .27f, .32f), false, 7, width < 50 ? 22 : 16);
        Place((RectTransform)button.transform, x, y, width, 38);
        return button;
    }

    public bool ContainsPointer()
    {
        var events = UnityEngine.EventSystems.EventSystem.current;
        int pointer = Input.touchCount > 0 ? Input.GetTouch(0).fingerId : -1;
        return (events != null && events.IsPointerOverGameObject(pointer)) ||
            (Panel.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(root, Input.mousePosition));
    }

    void SetCompact(bool value)
    {
        compact = value;
        foldLabel.text = compact ? "+" : "−";
        details.gameObject.SetActive(!compact);
        root.sizeDelta = new Vector2(Width, compact ? 152 : 440);
    }

    public void ShowFood(Food item)
    {
        cell.gameObject.SetActive(false);
        food.gameObject.SetActive(true);
        root.sizeDelta = new Vector2(Width, item.isMutagen ? 146 : 112);
        foodTitle.text = item.isMutagen ? "Мутаген" : "Еда";
        foodTitle.color = item.isMutagen ? Purple : VisualTokens.Mint;
        foodBody.text = item.isMutagen
            ? $"Энергия: 0\nВсе характеристики +{Bacterium.MutagenPercent}% на {Bacterium.MutagenDuration:0} с\nПовторный подбор обновляет таймер"
            : $"Энергия: {item.amount:F1}\nРадиус: {item.radius:F2}";
    }

    public void SelectCell(Bacterium b)
    {
        food.gameObject.SetActive(false);
        cell.gameObject.SetActive(true);
        SetCompact(compact);
        reserve.anchorMax = new Vector2(Fraction(b), 1);
    }

    static float Fraction(Bacterium b) => Mathf.Clamp01(b.EnergyFraction);

    public void ShowCell(Bacterium b, bool following, float maintenance)
    {
        title.text = $"{(b.isEnemy ? "Враг" : "Игрок")} · поколение {b.visualGeneration + 1}";
        title.color = b.isEnemy ? VisualTokens.Rival : VisualTokens.Ally;
        followLabel.text = following ? "Отвязать" : "Следить";
        followLabel.color = following ? VisualTokens.Mint : Color.white;
        age.text = b.lifeLimit > 0 ? $"Возраст {(int)b.age} / {b.lifeLimit} тактов" : $"{(int)b.age} с";
        bool dying = b.animState == Bacterium.AnimState.Dying;
        bool splitting = b.animState == Bacterium.AnimState.Dividing || b.divisionSeparationTimer > 0;
        var state = BacteriumStatusResolver.Resolve(splitting, dying,
            BacteriaMovement.IsValidEnemyTarget(b, b.targetEnemy), b.wantToAttack,
            b.wantsToFlee, b.postImpulseFleeTimer > 0);
        status.text = BacteriumStatusLabels.Get(state);
        energyCaption.text = b.SavingEnergy && !dying ? "Экономия энергии" : "Энергия";
        status.color = state switch
        {
            BacteriumStatus.Attacking => VisualTokens.Rival,
            BacteriumStatus.Fleeing => new Color(1, .73f, .37f),
            BacteriumStatus.Dividing => VisualTokens.Ally,
            BacteriumStatus.Dying => Muted,
            _ => VisualTokens.Mint
        };
        float fraction = Fraction(b);
        reserve.GetComponent<Image>().color = fraction < .2f ? VisualTokens.Rival : VisualTokens.Mint;
        reserve.anchorMax = new Vector2(Mathf.MoveTowards(reserve.anchorMax.x, fraction, Time.unscaledDeltaTime * 4), 1);
        energy.text = $"{b.energy:F1} / {b.EffectiveCapacity:F1}";
        fatValue.text = $"{b.fat:F1} / {b.EffectiveCapacity:F1}";
        fatBar.anchorMax = new Vector2(b.EffectiveCapacity > 0f ? Mathf.Clamp01(b.fat / b.EffectiveCapacity) : 0f, 1);
        bool boosted = b.mutagenRemaining > 0;
        energy.color = boosted ? Purple : Ink;
        if (compact) return;

        float step = Time.fixedDeltaTime;
        float fatRate = b.FatForMaintenance(maintenance * step) / step;
        drain.text = $"Энергия −{maintenance - fatRate:F2}   Жир −{fatRate:F2}/с";
        bonus.gameObject.SetActive(boosted);
        timer.anchorMax = new Vector2(Mathf.Clamp01(b.mutagenRemaining / Bacterium.MutagenDuration), 1);
        if (boosted) bonus.text = $"Мутаген +{Bacterium.MutagenPercent}% · {b.mutagenRemaining:F1} с";
        speed.color = radius.color = boosted ? Purple : Ink;
        speed.text = $"{b.EffectiveSpeed:F2}";
        radius.text = $"{b.EffectiveRadius:F2}";
        float cost = b.DivisionCost;
        chance.text = $"{b.DivisionChance() * 100:F2}%" + (b.FatBonus ? "  (+20%)" : "");
        chance.color = b.FatBonus ? VisualTokens.Mint : Ink;
        price.text = $"{cost:F1}";
        drop.text = $"{b.divisionMemoryEnergy:F1}";
        Kill.interactable = !dying && !splitting;
        Divide.interactable = Kill.interactable && b.CanDivide;
        divideLabel.text = dying ? "Умирает" : splitting ? "Рождается" :
            b.divisionChanceMax <= 0f ? "Роды отключены" :
            Divide.interactable ? "Родить" : "Нужно >40% энергии";
        daughter.text = Divide.interactable ? $"{BacteriaDivision.DaughterEnergy(b.energy, cost):F1}" : "—";
    }

    public void Portrait(SpriteRenderer shell, SpriteRenderer nucleus, SpriteRenderer aura)
    {
        body.sprite = shell.sprite;
        body.color = shell.color;
        core.sprite = nucleus.sprite;
        core.color = nucleus.color;
        glow.enabled = aura.enabled;
        glow.sprite = aura.sprite;
        glow.color = aura.color;
        float portraitScale = Mathf.Min(1f, .69f / Mathf.Max(.001f, shell.transform.localScale.x));
        body.rectTransform.localScale = shell.transform.localScale * (portraitScale / .6f);
        core.rectTransform.localScale = nucleus.transform.localScale * (portraitScale / .3f);
        core.rectTransform.anchoredPosition = body.rectTransform.anchoredPosition +
            (Vector2)(nucleus.transform.position - shell.transform.position) * (52 * portraitScale / .6f);
    }
}
