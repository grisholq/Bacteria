using UnityEngine;

public sealed class BacteriaPhysicsAgent : MonoBehaviour
{
    public BacteriaSim sim;
    public Bacterium cell;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (sim != null) sim.HandleBacteriaCollision(cell, collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (sim != null) sim.HandleBacteriaCollision(cell, collision);
    }
}
