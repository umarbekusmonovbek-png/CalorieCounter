using CalorieCounter.Domain.Entities;
using System.Text.Json;
using System.IO;

namespace CalorieCounter.Application.Services
{
    public class UserSettingsService
    {
        private readonly string _settingsFilePath;
        private UserProfile _userProfile;

        public UserSettingsService()
        {
            _settingsFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CalorieCounter",
                "settings.json");

            LoadSettings();
        }

        public UserProfile GetUserProfile()
        {
            return _userProfile;
        }

        public void SaveUserProfile(UserProfile profile)
        {
            _userProfile = profile;
            SaveSettings();
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                {
                    var json = File.ReadAllText(_settingsFilePath);
                    _userProfile = JsonSerializer.Deserialize<UserProfile>(json) ?? new UserProfile();
                }
                else
                {
                    _userProfile = new UserProfile();
                }
            }
            catch (Exception)
            {
                _userProfile = new UserProfile();
            }
        }

        private void SaveSettings()
        {
            try
            {
                var directory = Path.GetDirectoryName(_settingsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_userProfile, options);
                File.WriteAllText(_settingsFilePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения настроек: {ex.Message}");
            }
        }
    }
}