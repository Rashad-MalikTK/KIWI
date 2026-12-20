using Microsoft.Data.SqlClient;
using System.Data;

namespace KIWI.Services
{
    public class SessionTokenService : ISessionTokenService
    {
        private readonly IDbHelper _dbHelper;

        public SessionTokenService(IDbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public int Claim(int userId, string token, bool force)
        {
            SqlParameter[] parameters =
            {
                new("@UserId", SqlDbType.Int) { Value = userId },
                new("@TokenNumber", SqlDbType.NVarChar, 64) { Value = token },
                new("@Force", SqlDbType.Bit) { Value = force }
            };
            object? result = _dbHelper.ExecuteScalar("SP_ClaimUserSession", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public bool IsCurrent(int userId, string token)
        {
            SqlParameter[] parameters =
            {
                new("@UserId", SqlDbType.Int) { Value = userId },
                new("@TokenNumber", SqlDbType.NVarChar, 64) { Value = token }
            };
            object? result = _dbHelper.ExecuteScalar("SP_IsCurrentUserSession", parameters);
            return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
        }

        public void Release(int userId, string token)
        {
            SqlParameter[] parameters =
            {
                new("@UserId", SqlDbType.Int) { Value = userId },
                new("@TokenNumber", SqlDbType.NVarChar, 64) { Value = token }
            };
            _dbHelper.ExecuteNonQuery("SP_ReleaseUserSession", parameters);
        }
    }
}
