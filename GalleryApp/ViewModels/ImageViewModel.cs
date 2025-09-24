using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GalleryApp.ViewModels
{
    public class ImageViewModel : IQueryAttributable, INotifyPropertyChanged
    {
        private ImageSource _imageSource;
        private string _creationDate;

        public ImageSource ImageSource
        {
            get => _imageSource;
            set
            {
                _imageSource = value;
                OnPropertyChanged();
            }
        }

        public string CreationDate
        {
            get => _creationDate;
            set
            {
                _creationDate = value;
                OnPropertyChanged();
            }
        }

        public void LoadImage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;

            if (File.Exists(filePath))
            {
                ImageSource = ImageSource.FromFile(filePath);

                var creationTime = File.GetCreationTime(filePath);
                CreationDate = $"Создано: {creationTime:dd.MM.yyyy HH:mm}";
            }
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query["filePath"] is string filePath)
            {
                LoadImage(Uri.UnescapeDataString(filePath));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
