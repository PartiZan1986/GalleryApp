using GalleryApp.Views;

namespace GalleryApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Регистрация маршрутов
            Routing.RegisterRoute("gallery", typeof(GalleryPage));
            Routing.RegisterRoute("imageview", typeof(ImageViewPage));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}