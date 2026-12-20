using Microsoft.Data.SqlClient;
using System.Data;

namespace KIWI.Services
{
    public class ThemeSettingsService : IThemeSettingsService
    {
        private readonly IDbHelper _dbHelper;

        public ThemeSettingsService(IDbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public int GetOrCreateModeType(int userId)
        {
            var parameters = new[]
            {
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId }
            };
            DataTable result = _dbHelper.ExecuteDataTable("SP_GetOrCreateUserTheme", parameters);
            if (result.Rows.Count == 0 || result.Rows[0]["ModeType"] == DBNull.Value)
            {
                throw new InvalidOperationException("The user's theme setting could not be loaded.");
            }

            int modeType = Convert.ToInt32(result.Rows[0]["ModeType"]);
            if (modeType is not (1 or 2))
            {
                throw new InvalidOperationException("The user's theme setting contains an unsupported mode.");
            }

            return modeType;
        }

        public void SaveModeType(int userId, int modeType)
        {
            if (modeType is not (1 or 2))
            {
                throw new ArgumentOutOfRangeException(nameof(modeType), "Theme mode must be 1 (light) or 2 (dark).");
            }

            var parameters = new[]
            {
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
                new SqlParameter("@ModeType", SqlDbType.TinyInt) { Value = modeType }
            };
            object? result = _dbHelper.ExecuteScalar("SP_SaveUserTheme", parameters);
            if (result == null || result == DBNull.Value || Convert.ToInt32(result) != 1)
            {
                throw new InvalidOperationException("The user's theme setting could not be saved.");
            }
        }
    }
}
