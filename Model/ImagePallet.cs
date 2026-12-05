using System.IO;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model
{
    public class ImagePallet
    {
        public IList<PaletteTileItem> Pallet { get; set; }

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".bmp", ".png" };

        public int Size { get; }

        public ImagePallet()
        {
            this.Pallet = new List<PaletteTileItem>();
            this.Size = 50;
        }

        public int Count() => this.Pallet.Count;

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
                BitmapImage bitmap = ImageUtils.LoadImage(file);
                this.Pallet.Add(new PaletteTileItem(bitmap));
            }
        }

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

        public void RemoveImage(PaletteTileItem tile)
        {
            this.Pallet.Remove(tile);
        }

        public void Clear()
        {
            this.Pallet.Clear();
        }

        public void ResetUsage()
        {
            foreach (var tile in this.Pallet)
            {
                tile.IsUsedInCurrentCycle = false;
            }
        }

        /// <summary>
        /// Gets the selected tile closest in color, respecting round-robin usage and adjacent exclusions.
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

            PaletteTileItem closestTile = candidates[0];
            int minDistanceSquared = int.MaxValue;

            foreach (var tile in candidates)
            {
                int diffR = tile.AverageR - otherR;
                int diffG = tile.AverageG - otherG;
                int diffB = tile.AverageB - otherB;
                int distanceSquared = (diffR * diffR) + (diffG * diffG) + (diffB * diffB);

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
    }
}