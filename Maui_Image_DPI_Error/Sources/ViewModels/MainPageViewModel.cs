using CommunityToolkit.Mvvm.ComponentModel;
using Maui_Image_DPI_Error.Sources.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maui_Image_DPI_Error.Sources.ViewModels;
public partial class MainPageViewModel : ObservableObject
{
  [ObservableProperty]
  public partial ImageSource MyImageSource { get; set; }

  public MainPageViewModel()
  {
    var defaultImagePath = $"{ImageUtils.DEFAULT_TEMP_LOGO_PATH}{ImageUtils.CurrentExtension}";
    if (File.Exists(defaultImagePath))
      MyImageSource = ImageSource.FromStream(() => new FileStream(defaultImagePath, FileMode.Open, FileAccess.Read, FileShare.Read));
    else
      MyImageSource = ImageSource.FromFile("dotnet_bot.png");
  }
}
