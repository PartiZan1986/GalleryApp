using GalleryApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GalleryApp.Models;

namespace GalleryApp.Services
{
    public interface IImageService
    {
        Task<List<ImageFile>> GetImagesAsync();
        Task<bool> DeleteImageAsync(string filePath);
    }
}

