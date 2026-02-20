public class MockSaveSystem
{
    public string savedData;

    public void Save(string json)
    {
        savedData = json;
    }

    public string Load()
    {
        return savedData;
    }
}