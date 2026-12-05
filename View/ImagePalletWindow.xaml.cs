using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.View
{
    public partial class ImagePalletWindow
    {
        private readonly ObservableCollection<PaletteTileItem> displayItems;
        private readonly Action<PaletteTileItem>? onRemoveImage;

        public ImagePalletWindow(
            IEnumerable<PaletteTileItem> tiles,
            Action<PaletteTileItem>? onRemoveImage = null)
        {
            this.InitializeComponent();
            this.onRemoveImage = onRemoveImage;

            this.displayItems = new ObservableCollection<PaletteTileItem>(tiles);
            this.ImageListView.ItemsSource = this.displayItems;
        }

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
    }
}