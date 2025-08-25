using Maui_Image_DPI_Error.Sources.Views;
using Microsoft.Maui.Graphics.Platform;
using System.Drawing;
using System.Drawing.Drawing2D;
using Image =
#if WINDOWS
  System.Drawing.Image;
#else
  Microsoft.Maui.Graphics.IImage;
#endif

using ImageFormat =
#if WINDOWS
  System.Drawing.Imaging.ImageFormat;
#else
  Microsoft.Maui.Graphics.ImageFormat;
#endif

namespace Maui_Image_DPI_Error.Sources.Utilities;

public enum ImageType
{
  Unknown,
  Jpeg,
  Bmp,
  Gif,
  Png,
  Pdf
}

public static class ImageUtils
{
  public const string BMP_EXTENSION = "bmp";
  public const string GIF_EXTENSION = "gif";
  public const string JPEG_EXTENSION = "jpg";
  public const string PNG_EXTENSION = "png";
  public const string PDF_EXTENSION = "pdf";
  public const string TEMP_IMAGE_FILE_NAME = "temp_image";
  public static readonly string DEFAULT_LOGO_PATH = Path.Combine(FileSystem.AppDataDirectory, "logos");
  public static readonly string DEFAULT_TEMP_LOGO_PATH = Path.Combine(DEFAULT_LOGO_PATH, TEMP_IMAGE_FILE_NAME);

  public static readonly Dictionary<ImageType, (string[], ImageFormat)> IMAGE_EXTENSIONS =
  new()
  {
        {ImageType.Bmp, ([BMP_EXTENSION], ImageFormat.Bmp)},
        {ImageType.Gif, ([GIF_EXTENSION], ImageFormat.Gif)},
        {ImageType.Jpeg, ([JPEG_EXTENSION, "jpeg", "jfif", "pjpeg", "pjp"], ImageFormat.Jpeg)},
        {ImageType.Png, ([PNG_EXTENSION], ImageFormat.Png)},
        {ImageType.Pdf, ([PDF_EXTENSION], ImageFormat.Tiff)}
  };



  public static string? CurrentExtension { get => field ?? $".{PNG_EXTENSION}"; private set; } = default;

  public async static Task PickImageAsync(CancellationToken cancellationToken = default)
  {
#if ANDROID
    if (await Permissions.CheckStatusAsync<Permissions.StorageRead>() != PermissionStatus.Granted)
      await Permissions.RequestAsync<Permissions.StorageRead>();
    if (await Permissions.CheckStatusAsync<Permissions.StorageWrite>() != PermissionStatus.Granted)
      await Permissions.RequestAsync<Permissions.StorageWrite>();
#endif
    var fileResult = await FilePicker.Default.PickAsync(PickOptions.Images);

    if (fileResult == null)
      MainPage.ViewModel.MyImageSource = ImageSource.FromFile("dotnet_bot.png");
    else
    {
      CurrentExtension = await _CustomStoreDownSizedImageAsync(fileResult, desiredHeight: 480);
      if (CurrentExtension != default)
        MainPage.ViewModel.MyImageSource = ImageSource.FromStream(() => new FileStream($"{DEFAULT_TEMP_LOGO_PATH}{CurrentExtension}", FileMode.Open, FileAccess.Read, FileShare.Read));
    }

    string? fileName = MainPage.ViewModel.MyImageSource?.ToString();
  }

  private static async Task<string?> _CustomStoreDownSizedImageAsync(FileResult? fileResult, string? toPath = default, float desiredWidth = float.MinValue, float desiredHeight = float.MinValue)
  {
    toPath ??= DEFAULT_LOGO_PATH;

    if (fileResult == default)
      return default;

    if (!Directory.Exists(toPath))
      Directory.CreateDirectory(toPath);

    using var pickedImageStream = new FileStream(fileResult.FullPath, FileMode.Open, FileAccess.Read);

    if (pickedImageStream == default)
      return default;

    var extension = Path.GetExtension(fileResult.FileName);

    toPath = Path.Combine(toPath, $"{TEMP_IMAGE_FILE_NAME}{extension}");

    if (File.Exists(toPath))
      File.Delete(toPath);

    if (!await pickedImageStream.ResizeAndSaveTo(toPath, extension[1..], desiredWidth, desiredHeight))
      return default;

    return extension;
  }

  public static ImageFormat GetImageFormat(this string extension)
  {
    if (string.IsNullOrWhiteSpace(extension))
      return ImageFormat.Png;///??

    foreach (var potentialType in IMAGE_EXTENSIONS)
    {
      if (potentialType.Value.Item1.Contains(extension))
        return potentialType.Value.Item2;
    }

    return ImageFormat.Png;///???
  }

  public static (bool result, float width, float height) ComputeTargetResolution(int sourceWidth, int sourceHeight, float width = float.MinValue, float height = float.MinValue)
  {
    if (sourceHeight <= 0 || sourceWidth <= 0)
      return (false, default, default);

    var ratio = (width >0 && height > 0)
          ? Math.Min(width/sourceWidth, height/sourceHeight)
          : width > 0 ? width/sourceWidth : height/sourceHeight;

    if (ratio <= 0)
      return (false, default, default);

    return (true, sourceWidth * ratio, sourceHeight * ratio);
  }

  public static Image? Resize(this Image image, float width = float.MinValue, float height = float.MinValue, bool disposeOriginal = false)
  {
    if (image == default)
      return default;

    var newResolution = ComputeTargetResolution((int)image.Width, (int)image.Height, width, height);

    if (!newResolution.result)
      return default;

    return
#if WINDOWS
      image.CustomResize(newResolution.width, newResolution.height, disposeOriginal);
#else
      image.Resize(newResolution.width, newResolution.height, ResizeMode.Fit, disposeOriginal);
#endif
  }

  /// Use customResize meanwhile the resize method is bugged.
  /// see : https://github.com/dotnet/maui/issues/31103
  public async static Task<bool> ResizeAndSaveTo(
    this Stream imageStream,
    string destinationPath,
    string extension = PNG_EXTENSION,
    float width = float.MinValue,
    float height = float.MinValue,
    bool disposeOriginal = false)
  {
    using
    var destinationStream =
             new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.Write, 4096,
#if WINDOWS
             false
#else
             true
#endif
             );

    if (destinationStream == default)
      return false;

    try
    {
      var image =
#if WINDOWS
      Image.FromStream(imageStream);
#else
      PlatformImage.FromStream(imageStream);
#endif

      if (image == default)
        return false;

      var resizedImage = image.Width <= width && image.Height <= height
        ? image
        : image.Resize(width, height, disposeOriginal);

      if (resizedImage == default)
        return false;


#if WINDOWS
      resizedImage.Save
#else
      await resizedImage.SaveAsync
#endif
          (destinationStream, extension.GetImageFormat());

      destinationStream.Flush();

      return true;
    }
    catch (Exception e)
    {
      return false;
    }
  }

#if WINDOWS
  public static Image? CustomResize(
    this Image image,
    float width,
    float height,
    bool disposeOriginal = false)
  {
    if ((width <= 0 && height <= 0) || image == default)
      return image;

    try
    {
      var bmp = new Bitmap((int)width, (int)height);

      using Graphics graphic = Graphics.FromImage(bmp);
      graphic.CompositingQuality = CompositingQuality.HighQuality;
      graphic.InterpolationMode = InterpolationMode.HighQualityBicubic;
      graphic.SmoothingMode = SmoothingMode.HighQuality;
      graphic.PixelOffsetMode = PixelOffsetMode.HighQuality;

      graphic.DrawImage(image, 0, 0, width, height);
      graphic.Dispose();

      if (disposeOriginal)
        image.Dispose();

      return bmp;
    }
    catch (Exception e)
    {
      return default;
    }
  }
#endif
}

