namespace Gclopes.FinVault.Identity.Services.Interfaces
{
    public interface ILoginAttemptStore
    {
        int GetGlobalFailures();
        int GetFailures(string email);
        void RegisterFailure(string email);
        void Reset(string email);
    }
}
