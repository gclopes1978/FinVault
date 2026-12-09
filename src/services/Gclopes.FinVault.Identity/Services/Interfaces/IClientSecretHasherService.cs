namespace Gclopes.FinVault.Identity.Services.Interfaces
{
    public interface IClientSecretHasherService
    {
        string HashSecret(string secret);
        bool VerifySecret(string secret, string storedHash);

    }
}
