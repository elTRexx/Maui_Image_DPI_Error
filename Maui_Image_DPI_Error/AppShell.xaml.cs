using Maui_Image_DPI_Error.Sources.Views;

namespace Maui_Image_DPI_Error;
public partial class AppShell : Shell
{
  public AppShell()
  {
    InitializeComponent();
    Routing.RegisterRoute(nameof(SelectPage), typeof(SelectPage));
  }
}
