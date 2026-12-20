namespace KIWI.Services
{
    public interface IThemeSettingsService
    {
        int GetOrCreateModeType(int userId);
        void SaveModeType(int userId, int modeType);
    }
}
