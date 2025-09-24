using GalleryApp.Models;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GalleryApp.Services
{
    public class ImageService : IImageService
    {
        public async Task<List<ImageFile>> GetImagesAsync()
        {
            var images = new List<ImageFile>();

            try
            {
                var imageFiles = new List<string>();

                // Путь к папке Camera на Android
                string cameraPath = "/storage/emulated/0/DCIM/Camera";

                if (!Directory.Exists(cameraPath))
                {
                    // Альтернативный путь
                    cameraPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Camera");
                }

                if (Directory.Exists(cameraPath))
                {
                    imageFiles.AddRange(Directory.GetFiles(cameraPath, "*.jpg"));
                    imageFiles.AddRange(Directory.GetFiles(cameraPath, "*.png"));
                    imageFiles.AddRange(Directory.GetFiles(cameraPath, "*.jpeg"));
                }

                // Путь к папке Download на Android
                var downloadPath = "/storage/emulated/0/Download";

                if (!Directory.Exists(downloadPath))
                {
                    // Альтернативный путь
                    downloadPath = "/sdcard/Download";
                }

                if (Directory.Exists(downloadPath))
                {
                    imageFiles.AddRange(Directory.GetFiles(downloadPath, "*.jpg"));
                    imageFiles.AddRange(Directory.GetFiles(downloadPath, "*.png"));
                    imageFiles.AddRange(Directory.GetFiles(downloadPath, "*.jpeg"));
                }

                if (imageFiles.Count == 0)
                {
                    return images;
                }

                imageFiles = imageFiles
                        .OrderByDescending(f => File.GetCreationTime(f))
                        .ToList();

                foreach (var filePath in imageFiles)
                {
                    var image = new ImageFile
                    {
                        FilePath = filePath,
                        FileName = Path.GetFileName(filePath),
                        CreationTime = File.GetCreationTime(filePath),
                        Thumbnail = ImageSource.FromFile(filePath)
                    };

                    images.Add(image);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки изображений: {ex.Message}");
            }

            return images;
        }

        public async Task<bool> DeleteImageAsync(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка удаления изображения: {ex.Message}");
                return false;
            }
        }
    }
}
