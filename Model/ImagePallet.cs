using System.IO;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model;

/// <summary>
/// Manages the image pallet used to generate mosaics.
/// </summary>
public class ImagePallet
{
    #region Fields

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".bmp", ".png" };

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets the pallet.
    /// </summary>
    /// <value>
    /// The pallet.
    /// </value>
    public IList<PaletteTileItem> Pallet { get; set; }

    /// <summary>
    /// Gets the size.
    /// </summary>
    /// <value>
    /// The size.
    /// </value>
    public int Size { get; }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ImagePallet"/> class.
    /// </summary>
    public ImagePallet()
    {
        this.Pallet = new List<PaletteTileItem>();
        this.Size = 50;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Counts this instance.
    /// </summary>
    /// <returns>The number of items in the pallet</returns>
    public int Count()
    {
        return this.Pallet.Count;
    }

    /// <summary>
    /// Loads the images from folder.
    /// </summary>
    /// <param name="folderPath">The folder path.</param>
    /// <exception cref="System.IO.DirectoryNotFoundException">The directory '{folderPath}' does not exist.</exception>
    public void LoadImagesFromFolder(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"The directory '{folderPath}' does not exist.");
        }

        var imageFiles = Directory.EnumerateFiles(folderPath)
            .Where(file => AllowedExtensions.Contains(Path.GetExtension(file).ToLowerInvariant()));

        foreach (var file in imageFiles)
        {
            var bitmap = ImageUtils.LoadImage(file);
            this.Pallet.Add(new PaletteTileItem(bitmap));
        }
    }
    
    /// <summary>
    /// Adds an image from a file.
    /// </summary>
    /// <param name="filePath">The file path.</param>
    public void AddImageFromFile(string filePath)
    {
        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.UriSource = new Uri(filePath);
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.EndInit();
        bitmap.Freeze();

        this.Pallet.Add(new PaletteTileItem(bitmap));
    }

    /// <summary>
    /// Removes the image.
    /// </summary>
    /// <param name="tile">The tile.</param>
    public void RemoveImage(PaletteTileItem tile)
    {
        this.Pallet.Remove(tile);
    }

    /// <summary>
    /// Clears this instance.
    /// </summary>
    public void Clear()
    {
        this.Pallet.Clear();
    }

    /// <summary>
    /// Resets the usage.
    /// </summary>
    public void ResetUsage()
    {
        foreach (var tile in this.Pallet)
        {
            tile.IsUsedInCurrentCycle = false;
        }
    }

    
    /// <summary>
    ///     Gets the selected tile closest in color, and adjacent exclusions.
    /// </summary>
    public PaletteTileItem MatchClosestImage(
        byte otherR,
        byte otherG,
        byte otherB,
        bool useOncePerCycle = false,
        IEnumerable<PaletteTileItem>? excludedNeighbors = null)
    {
        var selectedTiles = this.Pallet.Where(t => t.IsSelected).ToList();

        if (selectedTiles.Count == 0)
        {
            throw new InvalidOperationException("No selected images available in the pallet.");
        }

        var excludedSet = excludedNeighbors != null
            ? new HashSet<PaletteTileItem>(excludedNeighbors)
            : new HashSet<PaletteTileItem>();

        var candidates = selectedTiles.Where(t => !excludedSet.Contains(t)).ToList();

        if (candidates.Count == 0)
        {
            candidates = selectedTiles;
        }

        if (useOncePerCycle)
        {
            var unusedCandidates = candidates.Where(t => !t.IsUsedInCurrentCycle).ToList();

            if (unusedCandidates.Count == 0)
            {
                if (selectedTiles.All(t => t.IsUsedInCurrentCycle))
                {
                    this.ResetUsage();
                }

                unusedCandidates = candidates;
            }

            candidates = unusedCandidates;
        }

        var closestTile = candidates[0];
        var minDistanceSquared = int.MaxValue;

        foreach (var tile in candidates)
        {
            var diffR = tile.AverageR - otherR;
            var diffG = tile.AverageG - otherG;
            var diffB = tile.AverageB - otherB;
            var distanceSquared = diffR * diffR + diffG * diffG + diffB * diffB;

            if (distanceSquared < minDistanceSquared)
            {
                minDistanceSquared = distanceSquared;
                closestTile = tile;
            }
        }

        if (useOncePerCycle)
        {
            closestTile.IsUsedInCurrentCycle = true;
        }

        return closestTile;
    }

    #endregion
}