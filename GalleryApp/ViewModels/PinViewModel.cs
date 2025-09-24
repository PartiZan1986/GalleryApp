using GalleryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using GalleryApp.Views;

namespace GalleryApp.ViewModels
{
    public class PinViewModel : INotifyPropertyChanged
    {
        private readonly IAuthService _authService;
        private string _pin = "";
        private string _errorMessage = "";
        private bool _hasError = false;

        public PinViewModel()
        {
            _authService = new AuthService();

            ConfirmCommand = new Command(ExecuteConfirmCommand, () => IsPinComplete);

            PromptText = _authService.IsPinSet ? "Введите PIN-код" : "Установите новый PIN-код (4 цифры)";
        }

        public string Pin
        {
            get => _pin;
            set
            {
                if (_pin != value)
                {
                    _pin = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPinComplete));
                    ((Command)ConfirmCommand).ChangeCanExecute();
                }
            }
        }

        public string PromptText { get; }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public bool HasError
        {
            get => _hasError;
            set
            {
                _hasError = value;
                OnPropertyChanged();
            }
        }

        public bool IsPinComplete => Pin?.Length == 4;

        public ICommand ConfirmCommand { get; }

        private async void ExecuteConfirmCommand()
        {
            if (!IsPinComplete) return;

            try
            {
                var success = await _authService.ValidatePinAsync(Pin);

                if (success)
                {
                    await Shell.Current.GoToAsync("gallery");
                }
                else
                {
                    ErrorMessage = "Неверный PIN-код";
                    HasError = true;
                    Pin = "";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Ошибка: " + ex.Message;
                HasError = true;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
