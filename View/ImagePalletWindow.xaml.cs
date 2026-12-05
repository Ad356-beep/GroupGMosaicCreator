using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.View;
/// <summary>
/// Window containting all of the images within the image pallet. 
/// </summary>
/// <seealso cref="System.Windows.Window" />
/// <seealso cref="System.Windows.Markup.IComponentConnector" />
/// <seealso cref="System.Windows.Markup.IStyleConnector" />
public partial class ImagePalletWindow
{
    #region Fields

    private readonly ObservableCollection<PaletteTileItem> displayItems;
    private readonly Action<PaletteTileItem>? onRemoveImage;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ImagePalletWindow"/> class.
    /// </summary>
    /// <param name="tiles">The tiles.</param>
    /// <param name="onRemoveImage">The on remove image.</param>
    public ImagePalletWindow(
        IEnumerable<PaletteTileItem> tiles,
        Action<PaletteTileItem>? onRemoveImage = null)
    {
        this.InitializeComponent();
        this.onRemoveImage = onRemoveImage;

        this.displayItems = new ObservableCollection<PaletteTileItem>(tiles);
        this.ImageListView.ItemsSource = this.displayItems;
    }

    #endregion

    #region Methods

    private void RemoveImage_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: PaletteTileItem itemToRemove })
        {
            this.onRemoveImage?.Invoke(itemToRemove);
            this.displayItems.Remove(itemToRemove);
        }
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var item in this.displayItems)
        {
            item.IsSelected = true;
        }
    }

    private void DeselectAll_Click(object sender, RoutedEventArgs e)
    {
        foreach (var item in this.displayItems)
        {
            item.IsSelected = false;
        }
    }

    #endregion
}