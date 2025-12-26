using System;
using UnityEngine;

public class SimRunner : MonoBehaviour
{
    public SimProperties simProperties = new();
    public WavePhysics wavePhysics;
    public NodeRender nodeRender;

    public GravitySim gravitySim;
    public GravityRender gravityRender;

    void Start()
    {
        print("Simulation Starting...");
        InitGravitySim();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateGravitySim();
    }

    void InitWavePhysics()
    {
        wavePhysics = new WavePhysics();
        wavePhysics.Initialize(simProperties);

        nodeRender = new NodeRender();
        nodeRender.Initialize(wavePhysics.nodes);
    }

    void UpdateWavePhysics()
    {
        wavePhysics.Tick(Time.deltaTime);
        nodeRender.Render(wavePhysics.nodes);
    }

    void InitGravitySim()
    {
        gravitySim = new GravitySim();
        gravitySim.Initialize(simProperties);

        gravityRender = new GravityRender();
        gravityRender.Initialize(gravitySim.bodies);
    }

    void UpdateGravitySim()
    {
        gravitySim.Tick(Time.deltaTime);
        gravityRender.Update(gravitySim.bodies);
    }

}
