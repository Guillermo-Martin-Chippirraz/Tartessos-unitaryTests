using NUnit.Framework;

public class MissionRewardTests
{
    [Test]
    public void Mission_GivesReward_WhenCompleted()
    {
        var mission = new MockMission();
        mission.completed = true;

        bool reward = mission.GiveReward();

        Assert.IsTrue(reward);
    }
}