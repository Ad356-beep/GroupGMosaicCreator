using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.Controller;

/// <summary>
///     Controller class for the Mosaic application. Will generate a mosaic from a source image.
/// </summary>
public class MosaicController
{
    public MosaicController()
    {
        Output = new OutputImage(null);
        Pallet = new ImagePallet();
    }

    public void LoadSourceImage(string imageFile)
    {
        var currentGridSize = GridSize;
        Source = new SourceImage(imageFile);
        GridSize = currentGridSize;
    }

    public SourceImage? Source { get; set; }

    public OutputImage Output { get; set; }

    public ImagePallet Pallet { get; }

    public int GridSize
    {
        get => Source?.GridSize ?? Output.GridSize;
        set
        {
            Source.GridSize = value;
            Output.GridSize = value;
        }
    }

    public void GenerateSolidMosaic(bool useTriangles)
    {
        ValidateGenerationState();

        var bitmap = GetSourcePixelData(out var width, out var height, out var stride, out var sourcePixels);
        var outputPixels = new byte[sourcePixels.Length];
        var blockSize = GridSize;

        for (var y = 0; y < height; y += blockSize)
        {
            for (var x = 0; x < width; x += blockSize)
            {
                var blockWidth = Math.Min(blockSize, width - x);
                var blockHeight = Math.Min(blockSize, height - y);

                var (avgColors, _) = CalculateBlockAverageColors(
                    sourcePixels, stride, x, y, blockWidth, blockHeight, useTriangles);

                for (var pixelY = y; pixelY < y + blockHeight; pixelY++)
                {
                    for (var pixelX = x; pixelX < x + blockWidth; pixelX++)
                    {
                        var index = pixelY * stride + pixelX * 4;
                        var region = GetSubBlockIndex(pixelX - x, pixelY - y, blockSize, useTriangles);

                        outputPixels[index] = avgColors[region].B;
                        outputPixels[index + 1] = avgColors[region].G;
                        outputPixels[index + 2] = avgColors[region].R;
                        outputPixels[index + 3] = 255;
                    }
                }
            }
        }

        Output.Image = BitmapSource.Create(
            width,
            height,
            bitmap.DpiX,
            bitmap.DpiY,
            bitmap.Format,
            null,
            outputPixels,
            stride);
    }

    /// <summary>
    ///     Generates the image mosaic from the source image using the image pallet.
    /// </summary>
    public void GenerateImageMosaic()
    {
        ValidateGenerationState();

        if (Pallet == null || Pallet.Count() == 0)
            return;

        GetSourcePixelData(out var width, out var height, out var stride, out var sourcePixels);
        var blockSize = GridSize;

        // Cache frozen ImageBrushes so WPF shares one texture per tile across all grid cells
        var brushCache = new Dictionary<BitmapImage, ImageBrush>();
        var drawingVisual = new DrawingVisual();

        using (var context = drawingVisual.RenderOpen())
        {
            for (var y = 0; y < height; y += blockSize)
            {
                for (var x = 0; x < width; x += blockSize)
                {
                    var blockWidth = Math.Min(blockSize, width - x);
                    var blockHeight = Math.Min(blockSize, height - y);

                    var (avgColors, hasPixels) = CalculateBlockAverageColors(
                        sourcePixels, stride, x, y, blockWidth, blockHeight, useTriangles: false);

                    if (!hasPixels[0])
                        continue;

                    var avgColor = avgColors[0];
                    BitmapImage bestTile = Pallet.MatchClosestImage(avgColor.R, avgColor.G, avgColor.B);

                    // Create and freeze the ImageBrush once per unique tile
                    if (!brushCache.TryGetValue(bestTile, out var tileBrush))
                    {
                        tileBrush = new ImageBrush(bestTile);
                        tileBrush.Freeze();
                        brushCache[bestTile] = tileBrush;
                    }

                    var tileRect = new Rect(x, y, blockWidth, blockHeight);
                    context.DrawRectangle(tileBrush, null, tileRect);
                }
            }
        }

        var renderTarget = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        renderTarget.Render(drawingVisual);
        renderTarget.Freeze();

        Output.Image = renderTarget;
    }
    

    private void ValidateGenerationState()
    {
        if (Source?.Image == null)
            throw new InvalidOperationException("No source image loaded.");

        if (GridSize <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(GridSize),
                "Grid size must be greater than zero.");
    }

    private WriteableBitmap GetSourcePixelData(
        out int width,
        out int height,
        out int stride,
        out byte[] sourcePixels)
    {
        var bitmap = ImageUtils.ToWriteableBitmap(Source.Image);
        width = bitmap.PixelWidth;
        height = bitmap.PixelHeight;
        stride = width * 4;
        sourcePixels = new byte[stride * height];
        bitmap.CopyPixels(sourcePixels, stride, 0);

        return bitmap;
    }

    private (Color[] AverageColors, bool[] HasPixels) CalculateBlockAverageColors(
        byte[] sourcePixels,
        int stride,
        int startX,
        int startY,
        int blockWidth,
        int blockHeight,
        bool useTriangles)
    {
        var totalBlue = new long[2];
        var totalGreen = new long[2];
        var totalRed = new long[2];
        var pixelCounts = new int[2];

        for (var pixelY = startY; pixelY < startY + blockHeight; pixelY++)
        {
            for (var pixelX = startX; pixelX < startX + blockWidth; pixelX++)
            {
                var index = pixelY * stride + pixelX * 4;
                var region = GetSubBlockIndex(pixelX - startX, pixelY - startY, GridSize, useTriangles);

                totalBlue[region] += sourcePixels[index];
                totalGreen[region] += sourcePixels[index + 1];
                totalRed[region] += sourcePixels[index + 2];
                pixelCounts[region]++;
            }
        }

        var averageColors = new Color[2];
        var hasPixels = new bool[2];

        for (var i = 0; i < 2; i++)
        {
            if (pixelCounts[i] == 0)
                continue;

            hasPixels[i] = true;
            averageColors[i] = Color.FromRgb(
                (byte)(totalRed[i] / pixelCounts[i]),
                (byte)(totalGreen[i] / pixelCounts[i]),
                (byte)(totalBlue[i] / pixelCounts[i]));
        }

        return (averageColors, hasPixels);
    }

    private static int GetSubBlockIndex(int localX, int localY, int blockSize, bool useTriangles)
    {
        return useTriangles && localX + localY >= blockSize - 1 ? 1 : 0;
    }

    


    
}
