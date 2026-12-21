using UnityEngine;
using System.Collections.Generic;

public interface IBacteriaCombat
{
    void DetermineAttackChance(Bacterium cell, Dictionary<int, List<Bacterium>> bacteriaByTeam, SimulationRandom random);
    float CalculateDamage(float attack, float defense);
    void HandleCollision(Bacterium cell, Collision2D collision, System.Action<Bacterium> startDeathAnimation, SimulationRandom random);
}