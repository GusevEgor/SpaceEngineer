using NUnit.Framework;
using UnityEngine;

public class SceneFlowEditModeTests
{
    [Test]
    public void GetNextSceneName_ReturnsConfiguredRoute()
    {
        Assert.AreEqual(SceneFlowController.Level1Scene, SceneFlowController.GetNextSceneName(SceneFlowController.MainMenuScene));
        Assert.AreEqual(SceneFlowController.Level2Scene, SceneFlowController.GetNextSceneName(SceneFlowController.Level1Scene));
        Assert.AreEqual(SceneFlowController.Level3Scene, SceneFlowController.GetNextSceneName(SceneFlowController.Level2Scene));
        Assert.AreEqual(SceneFlowController.FinalScene, SceneFlowController.GetNextSceneName(SceneFlowController.Level3Scene));
        Assert.AreEqual(SceneFlowController.MainMenuScene, SceneFlowController.GetNextSceneName("Unknown"));
    }

    [Test]
    public void ResetGlobalState_RestoresTimeScaleAndGravity()
    {
        Time.timeScale = 0.25f;
        Physics2D.gravity = Vector2.left * 3f;

        SceneFlowController.ResetGlobalState();

        Assert.AreEqual(1f, Time.timeScale);
        Assert.AreEqual(Vector2.down * 9.81f, Physics2D.gravity);
    }
}
