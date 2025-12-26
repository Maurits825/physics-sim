using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public Vector2 position;

    public float height, nextHeight;
    public float velocity;

    public List<Node> neighborNodes;

    public Node(int x, int y)
    {
        position = new Vector2(x, y);
        velocity = 0;
        height = 0;
        nextHeight = 0;
        
        neighborNodes = new();
    }

    public float CalculateForce()
    {
        float force = 0f;
        foreach (Node neighbor in neighborNodes)
        {
            float hDiff = neighbor.height - height;
            force += hDiff * Mathf.Abs(hDiff);
        }
        return force;
    }
}
