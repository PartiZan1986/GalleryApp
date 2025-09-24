using GalleryApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GalleryApp.Services
{
    public interface IAuthService
    {
        bool IsPinSet { get; }
        Task<bool> ValidatePinAsync(string pin);
    }
}

