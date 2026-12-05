using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model;

/// <summary>
///     The image that is generated as the output of the mosaic creation process.
/// </summary>
public class OutputImage
{
    #region Properties

    /// <summary>
    ///     Gets or sets the image.
    /// </summary>
    /// <value>
    ///     The image.
    /// </value>
    public BitmapSource? Image { get; set; }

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
    ///     Initializes a new instance of the <see cref="OutputImage" /> class.
    /// </summary>
    /// <param name="image">The image.</param>
    public OutputImage(BitmapSource? image)
    {
        this.Image = image;
        this.GridSize = 0;
    }

    #endregion
}