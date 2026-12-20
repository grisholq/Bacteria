using UnityEngine;
using System.Collections.Generic;

public interface IBacteriaDivision
{
    void StartDivisionAnimation(Bacterium parent);
    void FinalizeDivision(Bacterium parent, List<Bacterium> allBacteria, SimulationRandom random);
    void UpdateDivisionAnimation(Bacterium cell, float deltaTime);
    bool CanAffordDivision(Bacterium cell);
    float GetDivisionCost(Bacterium cell);
}