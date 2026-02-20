using NUnit.Framework;

public class SaveGameTests
{
    [Test]
    public void SaveGame_StoresJSONCorrectly()
    {
        var saveSystem = new MockSaveSystem();
        string json = "{\"health\":100}";

        saveSystem.Save(json);

        Assert.AreEqual(json, saveSystem.savedData);
    }
}
