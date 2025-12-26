using UnityEngine;
public class PhysicsBody
{
    public float mass;
    public float radius;


    public Vector2 position;
    public Vector2 nextPosition;
    public Vector2 velocity;


    public PhysicsBody(float mass, float radius, Vector2 position, Vector2 velocity)
    {
        this.mass = mass;
        this.radius = radius;
        this.position = position;
        this.velocity = velocity;
        nextPosition = position;
    }
}
