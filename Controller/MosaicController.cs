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
    #region Properties

    /// <summary>
    /// Gets or sets the source.
    /// </summary>
    /// <value>
    /// The source.
    /// </value>
    public SourceImage? Source { get; set; }

    /// <summary>
    /// Gets or sets the output.
    /// </summary>
    /// <value>
    /// The output.
    /// </value>
    public OutputImage? Output { get; set; }

    /// <summary>
    /// Gets the pallet.
    /// </summary>
    /// <value>
    /// The pallet.
    /// </value>
    public ImagePallet? Pallet { get; }

    /// <summary>
    /// Gets or sets the size of the grid.
    /// </summary>
    /// <value>
    /// The size of the grid.
    /// </value>
    public int GridSize
    {
        get => this.Source?.GridSize ?? this.Output?.GridSize ?? 0;
        set
        {
            this.Source?.GridSize = value;
            this.Output?.GridSize = value;
        }
    }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MosaicController"/> class.
    /// </summary>
    public MosaicController()
    {
        this.Output = new OutputImage(null);
        this.Pallet = new ImagePallet();
    }

    #endregion

    #region Methods

    /// <summary>
    /// Loads the source image.
    /// </summary>
    /// <param name="imageFile">The image file.</param>
    public void LoadSourceImage(string imageFile)
    {
        var currentGridSize = this.GridSize;
        this.Source = new SourceImage(imageFile);
        this.GridSize = currentGridSize;
    }

    /// <summary>
    /// Generates the solid mosaic.
    /// </summary>
    /// <param name="useTriangles">if set to <c>true</c> [use triangles].</param>
    public void GenerateSolidMosaic(bool useTriangles)
    {
        this.validateGenerationState();

        var bitmap = this.getSourcePixelData(out var width, out var height, out var stride, out var sourcePixels);
        var outputPixels = new byte[sourcePixels.Length];
        var blockSize = this.GridSize;

        for (var y = 0; y < height; y += blockSize)
        {
            for (var x = 0; x < width; x += blockSize)
            {
                var blockWidth = Math.Min(blockSize, width - x);
                var blockHeight = Math.Min(blockSize, height - y);

                var (avgColors, _) = this.calculateBlockAverageColors(
                    sourcePixels, stride, x, y, blockWidth, blockHeight, useTriangles);

                for (var pixelY = y; pixelY < y + blockHeight; pixelY++)
                {
                    for (var pixelX = x; pixelX < x + blockWidth; pixelX++)
                    {
                        var index = pixelY * stride + pixelX * 4;
                        var region = getSubBlockIndex(pixelX - x, pixelY - y, blockSize, useTriangles);

                        outputPixels[index] = avgColors[region].B;
                        outputPixels[index + 1] = avgColors[region].G;
                        outputPixels[index + 2] = avgColors[region].R;
                        outputPixels[index + 3] = 255;
                    }
                }
            }
        }

        this.Output?.Image = BitmapSource.Create(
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
    /// <param name="useOncePerCycle">if set to <c>true</c> [use once per cycle].</param>
    /// <param name="preventAdjacentDuplicates">if set to <c>true</c> [prevent adjacent duplicates].</param>
    public void GenerateImageMosaic(bool useOncePerCycle = false, bool preventAdjacentDuplicates = false)
    {
        this.validateGenerationState();

        if (this.Pallet == null || this.Pallet.Count() == 0)
        {
            return;
        }

        if (this.Source == null)
        {
            return;
        }

        this.Pallet.ResetUsage();

        this.getSourcePixelData(out var width, out var height, out var stride, out var sourcePixels);
        var blockSize = this.GridSize;

        var cols = (int)Math.Ceiling((double)width / blockSize);
        var rows = (int)Math.Ceiling((double)height / blockSize);
        var placedTiles = new PaletteTileItem?[cols, rows];

        var brushCache = new Dictionary<PaletteTileItem, ImageBrush>();
        var drawingVisual = new DrawingVisual();

        using (var context = drawingVisual.RenderOpen())
        {
            for (var row = 0; row < rows; row++)
            {
                var y = row * blockSize;
                var blockHeight = Math.Min(blockSize, height - y);

                for (var col = 0; col < cols; col++)
                {
                    var x = col * blockSize;
                    var blockWidth = Math.Min(blockSize, width - x);

                    var (avgColors, hasPixels) = this.calculateBlockAverageColors(
                        sourcePixels, stride, x, y, blockWidth, blockHeight, false);

                    if (!hasPixels[0])
                    {
                        continue;
                    }

                    List<PaletteTileItem>? neighbors = null;
                    if (preventAdjacentDuplicates)
                    {
                        neighbors = new List<PaletteTileItem>();
                        if (col > 0 && placedTiles[col - 1, row] != null)
                        {
                            neighbors.Add(placedTiles[col - 1, row]!);
                        }

                        if (row > 0 && placedTiles[col, row - 1] != null)
                        {
                            neighbors.Add(placedTiles[col, row - 1]!);
                        }
                    }

                    var avgColor = avgColors[0];
                    var bestTile = this.Pallet.MatchClosestImage(
                        avgColor.R,
                        avgColor.G,
                        avgColor.B,
                        useOncePerCycle,
                        neighbors);

                    placedTiles[col, row] = bestTile;

                    if (!brushCache.TryGetValue(bestTile, out var tileBrush))
                    {
                        tileBrush = new ImageBrush(bestTile.Image);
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

        this.Output?.Image = renderTarget;
    }

    private void validateGenerationState()
    {
        if (this.Source?.Image == null)
        {
            return;
        }

        if (this.GridSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(this.GridSize),
                "Grid size must be greater than zero.");
        }
    }

    private WriteableBitmap getSourcePixelData(
        out int width,
        out int height,
        out int stride,
        out byte[] sourcePixels)
    {
        if (this.Source?.Image == null)
        {
            throw new InvalidOperationException("No source image loaded.");
        }

        var bitmap = ImageUtils.ToWriteableBitmap(this.Source.Image);
        width = bitmap.PixelWidth;
        height = bitmap.PixelHeight;
        stride = width * 4;
        sourcePixels = new byte[stride * height];
        bitmap.CopyPixels(sourcePixels, stride, 0);

        return bitmap;
    }

    private (Color[] AverageColors, bool[] HasPixels) calculateBlockAverageColors(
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
                var region = getSubBlockIndex(pixelX - startX, pixelY - startY, this.GridSize, useTriangles);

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
            {
                continue;
            }

            hasPixels[i] = true;
            averageColors[i] = Color.FromRgb(
                (byte)(totalRed[i] / pixelCounts[i]),
                (byte)(totalGreen[i] / pixelCounts[i]),
                (byte)(totalBlue[i] / pixelCounts[i]));
        }

        return (averageColors, hasPixels);
    }

    private static int getSubBlockIndex(int localX, int localY, int blockSize, bool useTriangles)
    {
        return useTriangles && localX + localY >= blockSize - 1 ? 1 : 0;
    }

    #endregion
}