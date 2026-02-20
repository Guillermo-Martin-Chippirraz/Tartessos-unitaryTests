using NUnit.Framework;

public class MissionProgressTests
{
    [Test]
    public void Mission_ProgressIncreases_WhenObjectiveCompleted()
    {
        var mission = new MockMission();

        mission.CompleteObjective();

        Assert.AreEqual(1, mission.progress);
    }
}