using NUnit.Framework;

public class UserRegistrationTests
{
    [Test]
    public void RegisterUser_WithValidData_ReturnsTrue()
    {
        var api = new MockUserAPI();

        bool result = api.Register("test@example.com", "Test1234", "Guillermo");

        Assert.IsTrue(result);
    }
}