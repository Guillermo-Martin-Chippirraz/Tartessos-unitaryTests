using NUnit.Framework;

public class LoadGameTests
{
    [Test]
    public void LoadGame_ReturnsStoredJSON()
    {
        var saveSystem = new MockSaveSystem();
        string json = "{\"mission\":2}";
        saveSystem.Save(json);

        string loaded = saveSystem.Load();

        Assert.AreEqual(json, loaded);
    }
}