using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model
{
    /// <summary>
    /// Contains the image pallet for the mosaic.
    /// </summary>
    public class ImagePallet
    {
        /// <summary>
        /// Gets or sets the image pallet.
        /// </summary>
        /// <value>
        /// The image pallet.
        /// </value>
        public IList<BitmapImage> Pallet { get; set; }

        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".bmp", ".png" };

        /// <summary>
        /// Gets the size.
        /// </summary>
        /// <value>
        /// The size.
        /// </value>
        public int size { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImagePallet"/> class.
        /// </summary>
        public ImagePallet()
        {
            this.Pallet = new List<BitmapImage>();
            this.size = 50;
        }
        
        public int Count()
        {
            return this.Pallet.Count;
        }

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
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(file);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze(); 

                this.Pallet.Add(bitmap);
            }

        }

        /// <summary>
        /// Removes the image.
        /// </summary>
        /// <param name="image">The image.</param>
        public void RemoveImage(BitmapImage image)
        {
            this.Pallet.Remove(image);
        }

        /// <summary>
        /// Gets the image closest in color to the specified color.
        /// </summary>
        /// <param name="otherR">The red component of the other color.</param>
        /// <param name="otherG">The green component of the other color.</param>
        /// <param name="otherB">The blue component of the other color.</param>
        /// <returns>The image closest in color.</returns>
        public BitmapImage MatchClosestImage(byte otherR, byte otherG, byte otherB)
        {
            byte thisR;
            byte thisG;
            byte thisB;


            BitmapImage closestImage = this.Pallet[0];

            foreach (var image in this.Pallet)
            {
                ImageUtils.GetAverageColor(image, out thisR, out thisG, out thisB);

                if(thisR < otherR && thisG < otherG && thisB < otherB)
                {
                    closestImage = image;
                }
            }
            return closestImage;
        }
    }
}
