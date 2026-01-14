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
        bodies = new();

        //SunEarthMoon();
        RandomSetup(200, Vector2.one * -150f, 200f);
        RandomSetup(200, Vector2.one * 150f, 200f, 1);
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

    public void RandomSetup(int total, Vector2 center, float radius, float clockwise = 1)
    {
        float middleMass = 2000f;
        for (int i = 0; i < total; i++)
        {
            float mass = Random.Range(0.5f, 7f);
            Vector2 pos = Random.insideUnitCircle * radius + center;
            Vector2 relativePos = pos - center;
            //veloctiy to orbit
            Vector2 velocity = Mathf.Sqrt(
                simProperties.gravitationalConstant * middleMass / relativePos.magnitude
                ) * RotateVector2(relativePos.normalized, clockwise * Mathf.PI / 2);
            PhysicsBody body = new(mass, mass * 0.5f, pos, velocity);

            bodies.Add(body);
        }

        //have a mass in the middle
        //so the masses orbit that?
        PhysicsBody middle = new(middleMass, 15f, center, Vector2.zero);
        bodies.Add(middle);
    }

    public void Tick(float deltaTime)
    {
        if (simProperties.gameSpeed <= 0)
        {
            return;
        }

        //TODO have some metric on avg time per tick
        //x ticks in last 10 sec -> 1 tick = xms

        //todo doesnt total ticks or something make more sense?
        totalDeltaTime += deltaTime;
        float tickPerDeltaTime = simProperties.timeStep / simProperties.gameSpeed;
        //like ticksToCalc += tickPerTime

        if (totalDeltaTime >= tickPerDeltaTime) //TODO remove?
        {
            while (totalDeltaTime >= tickPerDeltaTime)
            {
                totalDeltaTime -= tickPerDeltaTime;

                UpdatePhysicsBodiesFast(bodies);
                UpdateBodyCollisions(bodies);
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

    public void UpdatePhysicsBodiesFast(List<PhysicsBody> bodies)
    {
        for (int i = 0; i < bodies.Count; i++)
        {
            PhysicsBody b1 = bodies[i];
            for (int o = i + 1; o < bodies.Count; o++)
            {
                PhysicsBody b2 = bodies[o];

                Vector2 posDiff = b2.position - b1.position;
                float distance = posDiff.sqrMagnitude;
                Vector2 direction = posDiff.normalized;
                float force = simProperties.timeStep * simProperties.gravitationalConstant * (b1.mass * b2.mass / distance);

                Vector2 dv1 = force / b1.mass * direction;
                Vector2 dv2 = force / b2.mass * -direction;

                b1.velocity += dv1;
                b2.velocity += dv2;
            }

            b1.nextPosition = b1.position + b1.velocity * simProperties.timeStep;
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

    public Vector2 RotateVector2(Vector2 v, float thetaRad)
    {
        return new Vector2(
            v.x * Mathf.Cos(thetaRad) - v.y * Mathf.Sin(thetaRad),
            v.x * Mathf.Sin(thetaRad) + v.y * Mathf.Cos(thetaRad)
        );
    }

    public void UpdateBodyCollisions(List<PhysicsBody> bodies)
    {
        for (int i = 0; i < bodies.Count; i++)
        {
            PhysicsBody currentBody = bodies[i];
            for (int o = 0; o < bodies.Count; o++)
            {
                if (i == o) continue;


                PhysicsBody otherBody = bodies[o];
                float distance = Vector2.Distance(currentBody.position, otherBody.position);
                if (distance <= (0.6f * (currentBody.radius + otherBody.radius)))
                {
                    float totalMass = currentBody.mass + otherBody.mass;

                    currentBody.velocity = (currentBody.velocity * currentBody.mass + otherBody.velocity * otherBody.mass) / totalMass;
                    currentBody.position = (currentBody.position * currentBody.mass + otherBody.position * otherBody.mass) / totalMass;

                    currentBody.mass = totalMass;
                    currentBody.radius = Mathf.Sqrt(Mathf.Pow(currentBody.radius, 2) + Mathf.Pow(otherBody.radius, 2));
                    bodies.RemoveAt(o);

                    //just exit for now, fix later if multi collisions happen
                    //well have to sort out the list mutating
                    return;
                }
            }
        }
    }
}

