using System.Collections.Generic;
using UnityEngine;

public class GravitySim
{
    public List<PhysicsBody> bodies;
    public int totalBodies = 3;

    private float totalDeltaTime = 0f;
    private SimProperties simProperties;

    public void Initialize(SimProperties props)
    {
        //TODO maybe in constructor?
        simProperties = props;

        //bodies = new();
        //for (int i = 0; i < totalBodies; i++)
        //{
        //    PhysicsBody body = new(10, 1, Vector2.zero, Vector2.zero);
        //    bodies.Add(body);
        //}

        SunEarthMoon();
    }

    //fairly stable setup
    public void SunEarthMoon()
    {
        bodies = new();
        PhysicsBody sun = new(2000, 10, Vector2.zero, Vector2.zero);
        PhysicsBody earth = new(10, 1, new Vector2(50, 0), new Vector2(-2, -20));
        PhysicsBody moon = new(1, 0.2f, new Vector2(55, 0), new Vector2(-2, -23));

        bodies.Add(sun);
        bodies.Add(earth);
        bodies.Add(moon);
    }

    public void Tick(float deltaTime)
    {
        if (simProperties.gameSpeed <= 0)
        {
            return;
        }

        totalDeltaTime += deltaTime;
        float tickPerDeltaTime = simProperties.timeStep / simProperties.gameSpeed;

        if (totalDeltaTime >= tickPerDeltaTime)
        {
            while (totalDeltaTime >= tickPerDeltaTime)
            {
                totalDeltaTime -= tickPerDeltaTime;

                UpdatePhysicsBodies(bodies);
            }
        }
    }

    public void UpdatePhysicsBodies(List<PhysicsBody> bodies)
    {
        for (int i = 0; i < bodies.Count; i++)
        {
            PhysicsBody currentBody = bodies[i];
            for (int o = 0; o < bodies.Count; o++)
            {
                if (i == o) continue;

                currentBody.velocity += GetDeltaVelocity(currentBody, bodies[o]);
            }

            currentBody.nextPosition = currentBody.position + currentBody.velocity * simProperties.timeStep;
        }

        foreach (var body in bodies)
        {
            body.position = body.nextPosition;
        }
    }

    public Vector2 GetDeltaVelocity(PhysicsBody b1, PhysicsBody b2)
    {
        Vector2 posDiff = b2.position - b1.position;
        float distance = posDiff.sqrMagnitude;
        Vector2 direction = posDiff.normalized;
        Vector2 acceleration = simProperties.gravitationalConstant * (b2.mass / distance) * direction;

        Vector2 deltaV = acceleration * simProperties.timeStep;
        return deltaV;
    }
}

