using NUnit.Framework;

public class PasswordRecoveryTests
{
    [Test]
    public void RecoverPassword_WithExistingEmail_ReturnsTrue()
    {
        var api = new MockUserAPI();

        bool result = api.RecoverPassword("test@example.com");

        Assert.IsTrue(result);
    }
}
