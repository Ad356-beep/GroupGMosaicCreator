using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model;

/// <summary>
///     Individual images in the image pallet, with their average color and usage count.
/// </summary>
/// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
public class PaletteTileItem : INotifyPropertyChanged
{
    #region Fields

    private bool isSelected;

    #endregion

    #region Properties

    /// <summary>
    ///     Gets the image.
    /// </summary>
    /// <value>
    ///     The image.
    /// </value>
    public BitmapImage Image { get; }

    /// <summary>
    ///     Gets the average r.
    /// </summary>
    /// <value>
    ///     The average r.
    /// </value>
    public byte AverageR { get; }

    /// <summary>
    ///     Gets the average g.
    /// </summary>
    /// <value>
    ///     The average g.
    /// </value>
    public byte AverageG { get; }

    /// <summary>
    ///     Gets the average b.
    /// </summary>
    /// <value>
    ///     The average b.
    /// </value>
    public byte AverageB { get; }

    /// <summary>
    ///     Gets or sets a value indicating whether this instance is used in current cycle.
    /// </summary>
    /// <value>
    ///     <c>true</c> if this instance is used in current cycle; otherwise, <c>false</c>.
    /// </value>
    public bool IsUsedInCurrentCycle { get; set; }

    /// <summary>
    ///     Gets or sets a value indicating whether this instance is selected.
    /// </summary>
    /// <value>
    ///     <c>true</c> if this instance is selected; otherwise, <c>false</c>.
    /// </value>
    public bool IsSelected
    {
        get => this.isSelected;
        set
        {
            if (this.isSelected != value)
            {
                this.isSelected = value;
                this.OnPropertyChanged();
            }
        }
    }

    #endregion

    #region Constructors

    /// <summary>
    ///     Initializes a new instance of the <see cref="PaletteTileItem" /> class.
    /// </summary>
    /// <param name="image">The image.</param>
    /// <param name="isSelected">if set to <c>true</c> [is selected].</param>
    public PaletteTileItem(BitmapImage image, bool isSelected = true)
    {
        this.Image = image;
        this.isSelected = isSelected;

        ImageUtils.GetAverageColor(image, out var r, out var g, out var b);
        this.AverageR = r;
        this.AverageG = g;
        this.AverageB = b;
    }

    #endregion

    #region Methods

    /// <summary>
    ///     Occurs when a property value changes.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    ///     Called when [property changed].
    /// </summary>
    /// <param name="propertyName">Name of the property.</param>
    public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    #endregion
}