using GalleryApp.ViewModels;

namespace GalleryApp.Views;

public partial class GalleryPage : ContentPage
{
    public GalleryPage()
    {
        InitializeComponent();
        BindingContext = new GalleryViewModel();
    }
}