using System.Windows.Media.Imaging;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.Controller;

/// <summary>
///     Controller class for the Mosaic application. Will generate a mosaic from a source image.
/// </summary>
public class MosaicController
{
    public MosaicController(string fileName)
    {
        Source = new SourceImage(fileName);
        Output = new OutputImage(null);
        GridSize = 0;
    }

    public SourceImage Source { get; set; }

    public OutputImage Output { get; set; }

    public int GridSize
    {
        get => Source.GridSize;
        set
        {
            Source.GridSize = value;
            Output.GridSize = value;
        }
    }

    public void GenerateSolidMosaic()
    {
        if (Source?.Image == null) throw new InvalidOperationException("No source image loaded.");

        if (GridSize <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(GridSize),
                "Grid size must be greater than zero.");

        var bitmap =
            ImageUtils.ToWriteableBitmap(Source.Image);

        var width = bitmap.PixelWidth;
        var height = bitmap.PixelHeight;
        var blockSize = GridSize;

        var stride = width * 4;
        var sourcePixels = new byte[stride * height];
        var outputPixels = new byte[sourcePixels.Length];

        bitmap.CopyPixels(sourcePixels, stride, 0);

        for (var y = 0; y < height; y += blockSize)
        for (var x = 0; x < width; x += blockSize)
        {
            var blockWidth = Math.Min(blockSize, width - x);
            var blockHeight = Math.Min(blockSize, height - y);

            long totalBlue = 0;
            long totalGreen = 0;
            long totalRed = 0;

            for (var pixelY = y; pixelY < y + blockHeight; pixelY++)
            for (var pixelX = x; pixelX < x + blockWidth; pixelX++)
            {
                var index = pixelY * stride + pixelX * 4;

                totalBlue += sourcePixels[index];
                totalGreen += sourcePixels[index + 1];
                totalRed += sourcePixels[index + 2];
            }

            var pixelCount = blockWidth * blockHeight;

            var averageBlue = (byte)(totalBlue / pixelCount);
            var averageGreen = (byte)(totalGreen / pixelCount);
            var averageRed = (byte)(totalRed / pixelCount);

            for (var pixelY = y; pixelY < y + blockHeight; pixelY++)
            for (var pixelX = x; pixelX < x + blockWidth; pixelX++)
            {
                var index = pixelY * stride + pixelX * 4;

                outputPixels[index] = averageBlue;
                outputPixels[index + 1] = averageGreen;
                outputPixels[index + 2] = averageRed;
                outputPixels[index + 3] = 255;
            }
        }

        var outputBitmap = BitmapSource.Create(
            width,
            height,
            bitmap.DpiX,
            bitmap.DpiY,
            bitmap.Format,
            null,
            outputPixels,
            stride);

        Output.Image = outputBitmap;
    }
}