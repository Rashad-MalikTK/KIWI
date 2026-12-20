namespace KIWI.Services
{
    public interface ISessionTokenService
    {
        int Claim(int userId, string token, bool force);
        bool IsCurrent(int userId, string token);
        void Release(int userId, string token);
    }
}
