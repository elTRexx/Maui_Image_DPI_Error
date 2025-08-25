using Maui_Image_DPI_Error.Sources.ViewModels;
using Maui_Image_DPI_Error.Sources.Views;

namespace Maui_Image_DPI_Error.Sources.Views;
public partial class MainPage : ContentPage
{
  public static MainPageViewModel ViewModel { get; private set; }
  public MainPage(MainPageViewModel mainPageViewModel)
  {
    ViewModel = mainPageViewModel;
    InitializeComponent();
    BindingContext = mainPageViewModel;
  }

  private async void GoToSelectPage_Clicked(object sender, EventArgs e)
  {
    await Shell.Current.GoToAsync(nameof(SelectPage));
  }
}
