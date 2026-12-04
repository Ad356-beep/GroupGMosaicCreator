using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

using System.Windows.Media.Imaging;

using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.View
{
    /// <summary>
    /// Interaction logic for ImagePalletWindow.xaml
    /// </summary>
    public partial class ImagePalletWindow
    {
        private readonly ObservableCollection<PaletteTileItem> displayItems;
        private readonly Action<BitmapImage>? onRemoveImage;
        private readonly Action<BitmapImage, bool>? onSelectionChanged;

        public ImagePalletWindow(
            IEnumerable? bitmaps,
            Action<BitmapImage>? onRemoveImage = null,
            Func<BitmapImage, bool>? isImageSelected = null,
            Action<BitmapImage, bool>? onSelectionChanged = null)
        {
            this.InitializeComponent();
            this.onRemoveImage = onRemoveImage;
            this.onSelectionChanged = onSelectionChanged;

            var items = (bitmaps?.OfType<BitmapImage>() ?? Enumerable.Empty<BitmapImage>())
                .Select(img =>
                {
                    
                    bool selected = isImageSelected?.Invoke(img) ?? true;
                    var item = new PaletteTileItem(img, selected);
                    item.PropertyChanged += (_, e) =>
                    {
                        if (e.PropertyName == nameof(PaletteTileItem.IsSelected))
                        {
                            this.onSelectionChanged?.Invoke(item.Image, item.IsSelected);
                        }
                    };
                    return item;
                });

            this.displayItems = new ObservableCollection<PaletteTileItem>(items);
            this.ImageListView.ItemsSource = this.displayItems;
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: PaletteTileItem itemToRemove })
            {
                this.onRemoveImage?.Invoke(itemToRemove.Image);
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
    }
}
