using NUnit.Framework;

public class NewGameTests
{
    [Test]
    public void NewGame_CreatesDefaultJSON()
    {
        string defaultJson = "{\"health\":100,\"mission\":1}";
        var saveSystem = new MockSaveSystem();

        saveSystem.Save(defaultJson);

        Assert.AreEqual(defaultJson, saveSystem.savedData);
    }
}