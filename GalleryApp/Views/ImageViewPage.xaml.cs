using GalleryApp.ViewModels;

namespace GalleryApp.Views;

public partial class ImageViewPage : ContentPage
{
    public ImageViewPage()
    {
        InitializeComponent();
        BindingContext = new ImageViewModel();
    }
}