using UnityEngine;
using System.Collections.Generic;

public interface IBacteriaDivision
{
    void SetMutationRanges(Vector2 playerPercent, Vector2 enemyPercent);
    void StartDivisionAnimation(Bacterium parent, List<Bacterium> allBacteria, Transform cellsRoot);
    void FinalizeDivision(Bacterium parent, List<Bacterium> allBacteria, SimulationRandom random, Transform cellsRoot);
    void UpdateDivisionAnimation(Bacterium cell, float deltaTime);
    bool CanAffordDivision(Bacterium cell);
    float GetDivisionCost(Bacterium cell);
}
