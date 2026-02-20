public class MockUserAPI
{
    public bool Register(string email, string password, string username)
    {
        if (string.IsNullOrEmpty(email) || !email.Contains("@")) return false;
        if (password.Length < 8) return false;
        if (username.Length < 3) return false;

        return true;
    }

    public bool Login(string emailOrUser, string password)
    {
        if (emailOrUser == "test@example.com" && password == "Test1234")
            return true;

        return false;
    }

    public bool RecoverPassword(string email)
    {
        return email == "test@example.com";
    }
}
