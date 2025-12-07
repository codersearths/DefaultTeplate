namespace WebApplication1.Interfacess
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyHashedPassword(string Password, string hashedPassword);
    }
}
