using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model;

/// <summary>
///     Contains logic for the source image used in the mosaic creation process.
/// </summary>
public class SourceImage
{
    #region Properties

    /// <summary>
    ///     Gets or sets the image.
    /// </summary>
    /// <value>
    ///     The image.
    /// </value>
    public BitmapImage Image { get; set; }

    /// <summary>
    ///     Gets or sets the size of the grid.
    /// </summary>
    /// <value>
    ///     The size of the grid.
    /// </value>
    public int GridSize { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    ///     Initializes a new instance of the <see cref="SourceImage" /> class.
    ///     <param name="fileName">The name of the file.</param>
    /// </summary>
    public SourceImage(string fileName)
    {
        this.Image = ImageUtils.LoadImage(fileName);
        this.GridSize = 0;
    }

    #endregion
}