using NUnit.Framework;

public class UserLoginTests
{
    [Test]
    public void Login_WithCorrectCredentials_ReturnsTrue()
    {
        var api = new MockUserAPI();

        bool result = api.Login("test@example.com", "Test1234");

        Assert.IsTrue(result);
    }
}