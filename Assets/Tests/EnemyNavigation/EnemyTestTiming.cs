using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

// The test runner counts wall seconds. Each yield advances one simulated frame.
internal sealed class EnemyTestTiming
{
    private float previousCapture, previousScale;
    private int previousRenderInterval;
    private bool previousIgnoreLogs;
    private int startFrame;
    private double startWall, startSimulation;
    private double nextReport;

    public void Begin()
    {
        previousCapture = Time.captureDeltaTime;
        previousScale = Time.timeScale;
        previousRenderInterval = OnDemandRendering.renderFrameInterval;
        previousIgnoreLogs = LogAssert.ignoreFailingMessages;
        startFrame = Time.frameCount;
        startWall = Time.realtimeSinceStartupAsDouble;
        startSimulation = Time.timeAsDouble;
        nextReport = 30;

        Time.timeScale = 1f;
        Time.captureDeltaTime = 1f / 60f;
        LogAssert.ignoreFailingMessages = true;
        // No test samples pixels. Bone checks explicitly use AlwaysAnimate.
        OnDemandRendering.renderFrameInterval = 10;
    }

    public void BeginTraversal()
    {
        // Long route tests only. At 3.5 m/s a step covers 0.233 m, below the
        // 0.3 m body probe radius. Physics retains its own fixed timestep.
        Time.captureDeltaTime = 1f / 15f;
    }

    public string Elapsed => $"wall={Time.realtimeSinceStartupAsDouble - startWall:F2}s " +
        $"simulated={Time.timeAsDouble - startSimulation:F2}s frames={Time.frameCount - startFrame}";

    public void CheckProgress(string phase, int index)
    {
        if (Time.deltaTime <= 0f)
            Assert.Fail($"Simulation stopped during {phase} {index}, {Elapsed}");

        double wall = Time.realtimeSinceStartupAsDouble - startWall;
        if (wall < nextReport) return;
        Debug.Log($"[EnemyTiming] {TestContext.CurrentContext.Test.Name} {phase} {index}, {Elapsed}");
        nextReport = wall + 30;
    }

    public void Restore()
    {
        Time.captureDeltaTime = previousCapture;
        Time.timeScale = previousScale;
        OnDemandRendering.renderFrameInterval = previousRenderInterval;
        LogAssert.ignoreFailingMessages = previousIgnoreLogs;
        Debug.Log($"[EnemyTiming] {TestContext.CurrentContext.Test.Name} {Elapsed}");
    }
}
