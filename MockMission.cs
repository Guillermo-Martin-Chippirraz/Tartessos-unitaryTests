public class MockMission
{
    public bool completed = false;
    public int progress = 0;

    public void CompleteObjective()
    {
        progress++;
    }

    public bool GiveReward()
    {
        return completed;
    }
}