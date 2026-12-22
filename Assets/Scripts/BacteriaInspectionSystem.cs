using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Inspect-panel state, click targeting, and action callbacks.</summary>
public sealed class BacteriaInspectionSystem
{
    private enum Target { None, Food, Bacterium }

    private const float ClickRadius = 0.5f;

    private readonly GameObject panel;
    private readonly Text title;
    private readonly Text body;
    private readonly Image energyBar;
    private readonly GameObject actionsRow;
    private readonly Button divideButton;
    private readonly Button killButton;
    private readonly Camera cam;
    private readonly IList<Bacterium> bacteria;
    private readonly IList<Food> foods;
    private readonly BalanceConfig balanceConfig;
    private readonly Action<Bacterium> onDivide;
    private readonly Action<Bacterium> onKill;

    private LineRenderer rangeIndicator;

    private Target target = Target.None;
    private Food inspectedFood;
    private Bacterium inspectedBacterium;
    private bool panelWasVisible;

    public Bacterium InspectedBacterium => inspectedBacterium;

    public BacteriaInspectionSystem(GameObject panel, Text title, Text body, GameObject actionsRow,
        Button divideButton, Button killButton, Camera cam, IList<Bacterium> bacteria, IList<Food> foods,
        BalanceConfig balanceConfig, Action<Bacterium> onDivide, Action<Bacterium> onKill)
    {
        this.panel = panel;
        this.title = title;
        this.body = body;
        var track = new GameObject("Energy", typeof(Image)).GetComponent<Image>();
        track.transform.SetParent(panel.transform, false);
        track.transform.SetSiblingIndex(title.transform.GetSiblingIndex() + 1);
        track.gameObject.AddComponent<LayoutElement>().preferredHeight = 9;
        track.color = VisualTokens.Surface;
        energyBar = new GameObject("Reserve", typeof(Image)).GetComponent<Image>();
        energyBar.transform.SetParent(track.transform, false);
        UiFactory.StretchFull(energyBar.rectTransform);
        divideButton.image.color = Color.white;
        killButton.image.color = Color.white;
        this.actionsRow = actionsRow;
        this.divideButton = divideButton;
        this.killButton = killButton;
        this.cam = cam;
        this.bacteria = bacteria;
        this.foods = foods;
        this.balanceConfig = balanceConfig;
        this.onDivide = onDivide;
        this.onKill = onKill;

        divideButton.onClick.AddListener(OnDivideClicked);
        killButton.onClick.AddListener(OnKillClicked);

        var indicatorGo = new GameObject("RangeIndicator");
        indicatorGo.transform.SetParent(panel.transform, false);
        rangeIndicator = indicatorGo.AddComponent<LineRenderer>();
        rangeIndicator.useWorldSpace = true;
        rangeIndicator.loop = true;
        rangeIndicator.positionCount = 64;
        rangeIndicator.widthMultiplier = 0.05f;
        rangeIndicator.material = new Material(Shader.Find("Sprites/Default"));
        rangeIndicator.enabled = false;
    }

    public void HandleInput()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        if (!Input.GetMouseButtonDown(0)) return;

        Vector2 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        for (int i = foods.Count - 1; i >= 0; i--)
        {
            Food food = foods[i];
            if ((food.pos - mouseWorldPos).sqrMagnitude <= ClickRadius * ClickRadius)
            {
                SelectFood(food);
                return;
            }
        }

        for (int i = bacteria.Count - 1; i >= 0; i--)
        {
            Bacterium cell = bacteria[i];
            if ((cell.pos - mouseWorldPos).sqrMagnitude <= ClickRadius * ClickRadius)
            {
                SelectBacterium(cell);
                return;
            }
        }

        Clear();
    }

    public void Refresh()
    {
        if (panel == null) return;

        if (target == Target.Bacterium && (inspectedBacterium == null || !bacteria.Contains(inspectedBacterium)))
            Clear();
        if (target == Target.Food && (inspectedFood == null || !foods.Contains(inspectedFood)))
            Clear();
        if (target == Target.None)
        {
            title.text = string.Empty;
            body.text = string.Empty;
            actionsRow.SetActive(false);
            return;
        }

        if (target == Target.Food)
        {
            bool bonus = inspectedFood.isMutagen;
            title.text = bonus ? "Мутаген" : "Еда";
            title.color = bonus ? new Color(0.85f, 0.65f, 1f) : VisualTokens.FoodMint;
            rangeIndicator.enabled = false;
            energyBar.transform.parent.gameObject.SetActive(false);
            panel.GetComponent<RectTransform>().sizeDelta = bonus ? new Vector2(430, 164) : new Vector2(300, 144);
            body.text = bonus
                ? $"Энергия: 0\nВсе характеристики +{Bacterium.MutagenPercent}% на {Bacterium.MutagenDuration:0} с\nПовторный подбор обновляет таймер"
                : $"Энергия: {inspectedFood.amount:F1}\nРадиус: {inspectedFood.radius:F2}";
            actionsRow.SetActive(false);
            return;
        }

        string teamName = inspectedBacterium.isEnemy ? "враг" : "игрок";
        float energyFraction = inspectedBacterium.energyCapacity > 0f
            ? inspectedBacterium.energy / inspectedBacterium.energyCapacity
            : 0f;
        float divisionChancePercent = inspectedBacterium.DivisionChance() * 100f;
        float energyCost = BacteriaEnergySystem.MaintenanceCost(inspectedBacterium.speed,
            inspectedBacterium.detectionRadius, inspectedBacterium.attack, inspectedBacterium.defense,
            inspectedBacterium.energyCapacity, balanceConfig.baseMaintenanceCost,
            balanceConfig.kAttack, balanceConfig.kDefense);

        title.text = $"Бактерия ({teamName})";
        title.color = inspectedBacterium.isEnemy ? VisualTokens.Rival : VisualTokens.Ally;
        bool boosted = inspectedBacterium.mutagenRemaining > 0f;
        panel.GetComponent<RectTransform>().sizeDelta = new Vector2(430, boosted ? 440 : 380);
        energyBar.transform.parent.gameObject.SetActive(true);
        energyBar.color = energyFraction < 0.2f ? VisualTokens.Rival : VisualTokens.Mint;
        float amount = Mathf.MoveTowards(energyBar.rectTransform.anchorMax.x, Mathf.Clamp01(energyFraction), Time.unscaledDeltaTime * 4);
        energyBar.rectTransform.anchorMax = new Vector2(amount, 1);
        bool alive = inspectedBacterium.animState == Bacterium.AnimState.None;
        divideButton.interactable = alive && inspectedBacterium.energy > BacteriaEnergySystem.DivisionCost(inspectedBacterium.divisionChanceMax);
        killButton.interactable = alive;
        body.text =
            $"Статус: {BacteriumStatusLabels.Get(inspectedBacterium.status)}\n" +
            (boosted ? $"Мутаген +{Bacterium.MutagenPercent}% · {inspectedBacterium.mutagenRemaining:F1} с\n" +
                $"Атака: {inspectedBacterium.attack:F2}   Защита: {inspectedBacterium.defense:F2}\n" : "") +
            $"Скорость: {inspectedBacterium.speed:F2}\n" +
            $"Шанс деления: {divisionChancePercent:F2}% / сек\n" +
            $"Энергия: {inspectedBacterium.energy:F1} / {inspectedBacterium.energyCapacity:F1}\n" +
            $"Радиус обнаружения: {inspectedBacterium.detectionRadius:F2}\n" +
            $"Расход: {energyCost:F2} / сек\n" +
            $"Плата за деление: {BacteriaEnergySystem.DivisionCost(inspectedBacterium.divisionChanceMax):F1}\n" +
            $"При смерти: {inspectedBacterium.divisionMemoryEnergy:F1} энергии еды";
        actionsRow.SetActive(true);
        UpdateRangeIndicator(inspectedBacterium);
    }

    public void Clear()
    {
        target = Target.None;
        inspectedFood = null;
        inspectedBacterium = null;
        if (rangeIndicator != null)
            rangeIndicator.enabled = false;
    }

    private void UpdateRangeIndicator(Bacterium cell)
    {
        if (rangeIndicator == null || cell == null) return;

        rangeIndicator.enabled = true;
        rangeIndicator.startColor = cell.isEnemy ? VisualTokens.Rival : VisualTokens.Ally;
        rangeIndicator.endColor = rangeIndicator.startColor;

        float radius = cell.detectionRadius;
        Vector3 center = new Vector3(cell.pos.x, cell.pos.y, 0f);
        int segments = rangeIndicator.positionCount;
        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            Vector3 point = center + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
            rangeIndicator.SetPosition(i, point);
        }
    }

    public void UpdateVisibility(bool simulationStarted, Button fallbackButton)
    {
        bool show = target != Target.None;
        if (panel != null) panel.SetActive(show);

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return;

        if (simulationStarted && fallbackButton != null && fallbackButton.gameObject.activeInHierarchy &&
            (eventSystem.currentSelectedGameObject == null || !eventSystem.currentSelectedGameObject.activeInHierarchy))
        {
            eventSystem.SetSelectedGameObject(fallbackButton.gameObject);
        }

        if (show && !panelWasVisible && divideButton != null && divideButton.isActiveAndEnabled && divideButton.interactable)
            eventSystem.SetSelectedGameObject(divideButton.gameObject);

        panelWasVisible = show;
    }

    private void SelectFood(Food food)
    {
        inspectedFood = food;
        inspectedBacterium = null;
        target = Target.Food;
    }

    private void SelectBacterium(Bacterium cell)
    {
        float fraction = cell.energyCapacity > 0f ? Mathf.Clamp01(cell.energy / cell.energyCapacity) : 0f;
        energyBar.rectTransform.anchorMax = new Vector2(fraction, 1);
        inspectedBacterium = cell;
        inspectedFood = null;
        target = Target.Bacterium;

        UpdateRangeIndicator(cell);
    }

    private void OnDivideClicked()
    {
        if (target == Target.Bacterium && inspectedBacterium != null && bacteria.Contains(inspectedBacterium))
            onDivide(inspectedBacterium);
    }

    private void OnKillClicked()
    {
        if (target == Target.Bacterium && inspectedBacterium != null && bacteria.Contains(inspectedBacterium))
            onKill(inspectedBacterium);
    }
}
