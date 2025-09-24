using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using Microsoft.Maui.Storage;

namespace GalleryApp.Services
{
    public class AuthService : IAuthService
    {
        private const string PinKey = "user_pin_hash";

        public bool IsPinSet => Preferences.ContainsKey(PinKey);

        public async Task<bool> ValidatePinAsync(string pin)
        {
            // Для асинхронности можно добавить небольшую задержку
            await Task.Delay(1);

            if (string.IsNullOrEmpty(pin) || pin.Length != 4)
                return false;

            if (!IsPinSet)
            {
                // Первая установка PIN
                SetPin(pin);
                return true;
            }
            else
            {
                // Проверка существующего PIN
                return VerifyPin(pin);
            }
        }

        private void SetPin(string pin)
        {
            var pinHash = HashPin(pin);
            Preferences.Set(PinKey, pinHash);
        }

        private bool VerifyPin(string pin)
        {
            var storedHash = Preferences.Get(PinKey, "");
            var inputHash = HashPin(pin);
            return storedHash == inputHash;
        }

        private string HashPin(string pin)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(pin);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
