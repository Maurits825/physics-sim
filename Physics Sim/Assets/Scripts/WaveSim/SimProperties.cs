using System;
using UnityEngine;

[Serializable]
public class SimProperties
{
    public float timeStep = 1 / 100.0f;
    public float gameSpeed = 1f;
    public float gravitationalConstant = 1f;
}
