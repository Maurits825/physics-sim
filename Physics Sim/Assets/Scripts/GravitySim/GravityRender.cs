using System.Collections.Generic;
using UnityEngine;

public class GravityRender
{
    private List<GameObject> bodyObjects;
    public void Initialize(List<PhysicsBody> bodies)
    {
        bodyObjects = new List<GameObject>();

        foreach (var body in bodies)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.transform.position = new Vector3(body.position.x, 0, body.position.y);
            obj.transform.localScale = 2f * body.radius * Vector3.one;

            bodyObjects.Add(obj);
        }
    }

    public void Update(List<PhysicsBody> bodies)
    {
        for (int i = 0; i < bodies.Count; i++)
        {
            PhysicsBody body = bodies[i];
            bodyObjects[i].transform.position = new Vector3(body.position.x, 0, body.position.y);
            bodyObjects[i].transform.localScale = 2f * body.radius * Vector3.one;
        }

        for (int i = bodies.Count; i < bodyObjects.Count; i++)
        {
            bodyObjects[i].SetActive(false);
        }
    }
}
