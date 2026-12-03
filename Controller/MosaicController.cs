using System.Windows.Media.Imaging;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.Controller;

/// <summary>
///     Controller class for the Mosaic application. Will generate a mosaic from a source image.
/// </summary>
public class MosaicController
{
    public MosaicController(String imageFile)
    {
        Source = new SourceImage(imageFile);
        Output = new OutputImage(null);
        GridSize = 0;
        Pallet = new ImagePallet();
    }

    public SourceImage Source { get; set; }

    public OutputImage Output { get; set; }

    public ImagePallet Pallet { get; }

    public int GridSize
    {
        get => Source.GridSize;
        set
        {
            Source.GridSize = value;
            Output.GridSize = value;
        }
    }

    public void GenerateSolidMosaic(bool useTriangles)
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


            var totalBlue = new long[2];
            var totalGreen = new long[2];
            var totalRed = new long[2];
            var pixelCounts = new int[2];

            for (var pixelY = y; pixelY < y + blockHeight; pixelY++)
            for (var pixelX = x; pixelX < x + blockWidth; pixelX++)
            {
                var index = pixelY * stride + pixelX * 4;

                var localX = pixelX - x;
                var localY = pixelY - y;

                var triangle = useTriangles &&
                               localX + localY >= blockSize - 1
                    ? 1
                    : 0;

                totalBlue[triangle] += sourcePixels[index];
                totalGreen[triangle] += sourcePixels[index + 1];
                totalRed[triangle] += sourcePixels[index + 2];
                pixelCounts[triangle]++;
            }

            var averageBlue = new byte[2];
            var averageGreen = new byte[2];
            var averageRed = new byte[2];

            for (var i = 0; i < 2; i++)
            {
                if (pixelCounts[i] == 0)
                    continue;

                averageBlue[i] = (byte)(totalBlue[i] / pixelCounts[i]);
                averageGreen[i] = (byte)(totalGreen[i] / pixelCounts[i]);
                averageRed[i] = (byte)(totalRed[i] / pixelCounts[i]);
            }

            for (var pixelY = y; pixelY < y + blockHeight; pixelY++)
            for (var pixelX = x; pixelX < x + blockWidth; pixelX++)
            {
                var index = pixelY * stride + pixelX * 4;

                var localX = pixelX - x;
                var localY = pixelY - y;

                var triangle = useTriangles &&
                               localX + localY >= blockSize - 1
                    ? 1
                    : 0;

                outputPixels[index] = averageBlue[triangle];
                outputPixels[index + 1] = averageGreen[triangle];
                outputPixels[index + 2] = averageRed[triangle];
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

    /// <summary>
    /// Generates the image mosaic from the source image using the image pallet.
    /// </summary>
    public void GenerateImageMosaic()
    {
        if(this.Pallet.Count() == 0)
        {
            return;
        }
    }
    }