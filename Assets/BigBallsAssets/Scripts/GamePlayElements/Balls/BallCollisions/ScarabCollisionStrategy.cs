using BigBalls.GameplayObjects;
using UnityEngine;

public class ScarabCollisionStrategy : ICollisionStrategy
{
    public bool HandleCollision (Ball ball, Collision collision)
    {
        if(collision.gameObject.TryGetComponent<Wall>(out _))
        {
            ball.EventHandler.Reflect(ball);
        }

        return false;
    }

    public void HandleTrigger (Ball ball, Collider other)
    {
    }
}
