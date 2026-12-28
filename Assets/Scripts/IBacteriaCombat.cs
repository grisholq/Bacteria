using UnityEngine;

public interface IBacteriaCombat
{
    void DetermineAttackChance(Bacterium cell, SimulationRandom random);
    void HandleCollision(Bacterium cell, Collision2D collision, System.Action<Bacterium> startDeathAnimation, SimulationRandom random);
}