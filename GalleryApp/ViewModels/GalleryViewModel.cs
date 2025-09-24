using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using GalleryApp.Models;
using GalleryApp.Services;

namespace GalleryApp.ViewModels
{
    public class GalleryViewModel : INotifyPropertyChanged
    {
        private readonly IImageService _imageService;
        private List<ImageFile> _images;
        private ImageFile _selectedImage;
        private bool _isLoading;

        public GalleryViewModel()
        {
            _imageService = new ImageService();
            LoadImagesCommand = new Command(async () => await LoadImagesAsync());
            OpenImageCommand = new Command(async () => await OpenImageAsync(), () => HasSelection);
            DeleteImageCommand = new Command(async () => await DeleteImageAsync(), () => HasSelection);

            // Загрузка изображений при создании
            LoadImagesCommand.Execute(null);
        }

        public List<ImageFile> Images
        {
            get => _images;
            set
            {
                _images = value;
                OnPropertyChanged();
            }
        }

        public ImageFile SelectedImage
        {
            get => _selectedImage;
            set
            {
                _selectedImage = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelection));
                ((Command)OpenImageCommand).ChangeCanExecute();
                ((Command)DeleteImageCommand).ChangeCanExecute();
            }
        }

        public bool HasSelection => SelectedImage != null;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadImagesCommand { get; }
        public ICommand OpenImageCommand { get; }
        public ICommand DeleteImageCommand { get; }

        private async Task LoadImagesAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            try
            {
                Images = await _imageService.GetImagesAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Ошибка", $"Не удалось загрузить изображения: {ex.Message}", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task OpenImageAsync()
        {
            if (SelectedImage == null) return;

            await Shell.Current.GoToAsync($"imageview?filePath={Uri.EscapeDataString(SelectedImage.FilePath)}");
        }

        private async Task DeleteImageAsync()
        {
            if (SelectedImage == null) return;

            var confirm = await Shell.Current.DisplayAlert(
                "Подтверждение",
                $"Удалить изображение {SelectedImage.FileName}?",
                "Удалить", "Отмена");

            if (confirm)
            {
                var success = await _imageService.DeleteImageAsync(SelectedImage.FilePath);
                if (success)
                {
                    // Удаляем из списка
                    var tempList = Images.ToList();
                    tempList.Remove(SelectedImage);
                    Images = tempList;
                    SelectedImage = null;
                }
                else
                {
                    await Shell.Current.DisplayAlert("Ошибка", "Не удалось удалить изображение", "OK");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
