using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model;

/// <summary>
///     Functions for working with images.
/// </summary>
public static class ImageUtils
{
    #region Fields

    private const int JpegQualityLevel = 90;

    #endregion

    #region Methods

    /// <summary>
    ///     Loads an image from the specified file path into a frozen <see cref="BitmapImage" />.
    /// </summary>
    /// <remarks>
    ///     Uses <see cref="BitmapCacheOption.OnLoad" /> to load the image immediately so the file
    ///     is not held open, then freezes the image for thread-safe access.
    /// </remarks>
    /// <param name="filename">The file path of the image to load.</param>
    /// <returns>A <see cref="BitmapImage" /> created from the specified path with the file data loaded into memory.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the filename is null.</exception>
    public static BitmapImage LoadImage(string filename)
    {
        ArgumentException.ThrowIfNullOrEmpty(filename);

        var image = new BitmapImage();

        image.BeginInit();
        image.UriSource = new Uri(filename);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.EndInit();
        image.Freeze();

        return image;
    }

    /// <summary>
    ///     Creates a WriteableBitmap from a BitmapSource, converting the source to 32-bit BGRA format when required.
    /// </summary>
    /// <remarks>
    ///     If the source format is not PixelFormats.Bgra32, it is converted to
    ///     PixelFormats.Bgra32 before creating the WriteableBitmap.
    /// </remarks>
    /// <param name="source">The source bitmap to convert.</param>
    /// <returns>A WriteableBitmap created from the source image in BGRA32 pixel format.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the source is null.</exception>
    public static WriteableBitmap ToWriteableBitmap(BitmapSource source)
    {
        if (source == null)
        {
            throw new ArgumentNullException(nameof(source));
        }

        // Force conversion to 32-bit BGRA so stride is always PixelWidth * 4
        if (source.Format != PixelFormats.Bgra32)
        {
            var converted = new FormatConvertedBitmap();
            converted.BeginInit();
            converted.Source = source;
            converted.DestinationFormat = PixelFormats.Bgra32;
            converted.EndInit();
            source = converted;
        }

        return new WriteableBitmap(source);
    }

    /// <summary>
    ///     Saves a bitmap image to a file using an encoder selected from the file extension.
    /// </summary>
    /// <remarks>
    ///     Uses JPEG encoding for .jpg/.jpeg files, BMP encoding for .bmp files, and PNG
    ///     encoding for all other extensions.
    /// </remarks>
    /// <param name="outputBitmapImage">The bitmap image to write to the file.</param>
    /// <param name="filename">The destination file path, including the file name and extension.</param>
    /// <exception cref="ArgumentNullException">Thrown when the outputBitmapImage or filename is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the filename is null or empty.</exception>
    public static void SaveImage(BitmapSource outputBitmapImage, string filename)
    {
        ArgumentNullException.ThrowIfNull(outputBitmapImage);
        ArgumentException.ThrowIfNullOrEmpty(filename);

        var fileExtension = Path.GetExtension(filename).ToLowerInvariant();

        BitmapEncoder encoder = fileExtension switch
        {
            ".bmp" => new BmpBitmapEncoder(),
            ".jpg" or ".jpeg" => new JpegBitmapEncoder { QualityLevel = JpegQualityLevel },
            ".png" => new PngBitmapEncoder(),
            _ => throw new InvalidDataException("Image file extension not supported.")
        };

        encoder.Frames.Add(BitmapFrame.Create(outputBitmapImage));

        using var stream = File.Create(filename);
        encoder.Save(stream);
    }

    /// <summary>
    /// Gets the average color.
    /// </summary>
    /// <param name="bitmap">The bitmap.</param>
    /// <param name="r">The r.</param>
    /// <param name="g">The g.</param>
    /// <param name="b">The b.</param>
    public static void GetAverageColor(BitmapSource bitmap, out byte r, out byte g, out byte b)
    {
        var normalizedBitmap = ToWriteableBitmap(bitmap);

        var width = normalizedBitmap.PixelWidth;
        var height = normalizedBitmap.PixelHeight;
        var stride = width * 4;
        var pixels = new byte[height * stride];
        normalizedBitmap.CopyPixels(pixels, stride, 0);

        long totalR = 0;
        long totalG = 0;
        long totalB = 0;
        var pixelCount = width * height;

        for (var i = 0; i < pixels.Length; i += 4)
        {
            totalB += pixels[i];
            totalG += pixels[i + 1];
            totalR += pixels[i + 2];
        }

        r = (byte)(totalR / pixelCount);
        g = (byte)(totalG / pixelCount);
        b = (byte)(totalB / pixelCount);
    }

    #endregion
}