using Maui_Image_DPI_Error.Sources.Utilities;

namespace Maui_Image_DPI_Error.Sources.Views;

public partial class SelectPage : ContentPage
{
  public SelectPage()
  {
    InitializeComponent();
    BindingContext = MainPage.ViewModel;
  }

  private async void SelectImage_Clicked(object sender, EventArgs e)
  {
    await ImageUtils.PickImageAsync();
  }
}