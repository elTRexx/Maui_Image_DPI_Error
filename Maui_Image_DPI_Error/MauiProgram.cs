using CommunityToolkit.Maui;
using Maui_Image_DPI_Error.Sources.ViewModels;
using Maui_Image_DPI_Error.Sources.Views;
using Microsoft.Extensions.Logging;

namespace Maui_Image_DPI_Error
{
  public static class MauiProgram
  {
    public static MauiApp CreateMauiApp()
    {
      var builder = MauiApp.CreateBuilder();
      builder
          .UseMauiApp<App>()
          .UseMauiCommunityToolkit()
          .ConfigureFonts(fonts =>
          {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
          });

#if DEBUG
      builder.Logging.AddDebug();
#endif

      builder.Services
        .AddSingleton<MainPageViewModel>()
        .AddSingleton<MainPage>()
        .AddSingleton<SelectPage>();

      return builder.Build();
    }
  }
}
