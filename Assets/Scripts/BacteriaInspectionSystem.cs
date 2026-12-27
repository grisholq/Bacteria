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

    private readonly InspectionView view;
    public bool Following { get; private set; }
    private readonly Camera cam;
    private readonly IList<Bacterium> bacteria;
    private readonly IList<Food> foods;
    private readonly BalanceConfig balanceConfig;
    private readonly Action<Bacterium> onDivide;
    private readonly Action<Bacterium> onKill;

    private LineRenderer rangeIndicator;

    private Target target = Target.None;
    private Food inspectedFood;
    private BacteriumRef selection;
    private Bacterium inspectedBacterium
    {
        get => selection.Value;
        set => selection = new BacteriumRef(value);
    }
    private bool panelWasVisible;

    public Bacterium InspectedBacterium => inspectedBacterium;

    public BacteriaInspectionSystem(InspectionView view, Camera cam, IList<Bacterium> bacteria,
        IList<Food> foods, BalanceConfig balanceConfig, Action<Bacterium> onDivide, Action<Bacterium> onKill)
    {
        this.view = view;
        view.Close.onClick.AddListener(Clear);
        view.Follow.onClick.AddListener(() => Following = inspectedBacterium != null && !Following);
        this.cam = cam;
        this.bacteria = bacteria;
        this.foods = foods;
        this.balanceConfig = balanceConfig;
        this.onDivide = onDivide;
        this.onKill = onKill;

        view.Divide.onClick.AddListener(OnDivideClicked);
        view.Kill.onClick.AddListener(OnKillClicked);

        var indicatorGo = new GameObject("RangeIndicator");
        indicatorGo.transform.SetParent(view.Panel.transform, false);
        rangeIndicator = indicatorGo.AddComponent<LineRenderer>();
        rangeIndicator.useWorldSpace = true;
        rangeIndicator.loop = true;
        rangeIndicator.positionCount = 64;
        rangeIndicator.widthMultiplier = 0.05f;
        rangeIndicator.material = new Material(Shader.Find("Sprites/Default"));
        rangeIndicator.enabled = false;
    }

    private bool pendingClick;
    private Food pressedFood;
    private BacteriumRef pressedCell;

    public void HandleInput(bool overUI, bool panned)
    {
        if (panned)
        {
            Following = false;
            pendingClick = false;
            return;
        }
        if (pendingClick && Input.GetMouseButtonUp(0))
        {
            pendingClick = false;
            if (overUI) return;
            CompleteClick();
            return;
        }
        if (!Input.GetMouseButtonDown(0) || overUI) return;
        pendingClick = true;
        pressedFood = null;
        pressedCell = default;

        Vector2 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        for (int i = foods.Count - 1; i >= 0; i--)
        {
            Food food = foods[i];
            if ((food.pos - mouseWorldPos).sqrMagnitude <= ClickRadius * ClickRadius)
            {
                pressedFood = food;
                return;
            }
        }

        for (int i = bacteria.Count - 1; i >= 0; i--)
        {
            Bacterium cell = bacteria[i];
            if ((cell.pos - mouseWorldPos).sqrMagnitude <= ClickRadius * ClickRadius)
            {
                pressedCell = new BacteriumRef(cell);
                return;
            }
        }
    }

    private void CompleteClick()
    {
        if (pressedFood != null) SelectFood(pressedFood);
        else if (pressedCell.Value != null) SelectBacterium(pressedCell.Value);
        else Clear();
    }

    // The portrait layers use the same index as the synchronized bacteria list.
    public int Refresh()
    {
        int index = inspectedBacterium == null ? -1 : bacteria.IndexOf(inspectedBacterium);
        if (target == Target.Bacterium && index < 0)
            Clear();
        if (target == Target.Food && (inspectedFood == null || !foods.Contains(inspectedFood)))
            Clear();
        if (target == Target.None) return -1;
        if (target == Target.Food)
        {
            view.ShowFood(inspectedFood);
            return -1;
        }

        float energyCost = BacteriaEnergySystem.MaintenanceCost(inspectedBacterium.speed,
            inspectedBacterium.detectionRadius,
            inspectedBacterium.energyCapacity, balanceConfig.baseMaintenanceCost);

        view.ShowCell(inspectedBacterium, Following, energyCost);
        UpdateRangeIndicator(inspectedBacterium);
        return index;
    }

    public void ForgetFood(Food food)
    {
        if (pressedFood == food)
        {
            pressedFood = null;
            pendingClick = false;
        }
        if (inspectedFood == food)
        {
            inspectedFood = null;
            target = Target.None;
        }
    }

    public void Clear()
    {
        pendingClick = false;
        pressedCell = default;
        pressedFood = null;
        Following = false;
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
        view.Panel.SetActive(show);

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null) return;

        if (simulationStarted && fallbackButton != null && fallbackButton.gameObject.activeInHierarchy &&
            (eventSystem.currentSelectedGameObject == null || !eventSystem.currentSelectedGameObject.activeInHierarchy))
        {
            eventSystem.SetSelectedGameObject(fallbackButton.gameObject);
        }

        if (show && !panelWasVisible && view.Divide != null && view.Divide.isActiveAndEnabled && view.Divide.interactable)
            eventSystem.SetSelectedGameObject(view.Divide.gameObject);

        panelWasVisible = show;
    }

    private void SelectFood(Food food)
    {
        Clear();
        inspectedFood = food;
        target = Target.Food;
    }

    private void SelectBacterium(Bacterium cell)
    {
        if (inspectedBacterium != cell) Following = false;
        view.SelectCell(cell);
        inspectedBacterium = cell;
        inspectedFood = null;
        target = Target.Bacterium;

        UpdateRangeIndicator(cell);
    }

    private bool CanAct => inspectedBacterium != null && bacteria.Contains(inspectedBacterium) &&
        inspectedBacterium.animState == Bacterium.AnimState.None && inspectedBacterium.divisionSeparationTimer <= 0;

    private void OnDivideClicked()
    {
        if (CanAct && inspectedBacterium.energy > BacteriaEnergySystem.DivisionCost(inspectedBacterium.divisionChanceMax))
            onDivide(inspectedBacterium);
    }

    private void OnKillClicked()
    {
        if (CanAct)
            onKill(inspectedBacterium);
    }
}
