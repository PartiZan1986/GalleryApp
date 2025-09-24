using GalleryApp.ViewModels;

namespace GalleryApp.Views;

public partial class PinPage : ContentPage
{
    public PinPage()
    {
        InitializeComponent();
        BindingContext = new PinViewModel();
    }

    private void OnPinTextChanged(object sender, TextChangedEventArgs e)
    {
        // Автоподтверждение при вводе 4 цифр
        if (e.NewTextValue?.Length == 4)
        {
            if (BindingContext is PinViewModel viewModel)
            {
                viewModel.ConfirmCommand.Execute(null);
            }
        }
    }
}