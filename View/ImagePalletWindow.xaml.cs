using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.View
{
    /// <summary>
    /// Interaction logic for ImagePalletWindow.xaml
    /// </summary>
    public partial class ImagePalletWindow : Window
    {
        private readonly ObservableCollection<BitmapImage> displayImages;
        private readonly Action<BitmapImage>? onRemoveImage;

        public ImagePalletWindow(IEnumerable? bitmaps, Action<BitmapImage>? onRemoveImage = null)
        {
            this.InitializeComponent();
            this.onRemoveImage = onRemoveImage;

            var items = bitmaps?.OfType<BitmapImage>() ?? Enumerable.Empty<BitmapImage>();
            this.displayImages = new ObservableCollection<BitmapImage>(items);

            this.ImageListView.ItemsSource = this.displayImages;
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: BitmapImage imageToRemove })
            {
                this.onRemoveImage?.Invoke(imageToRemove); 
                this.displayImages.Remove(imageToRemove); 
            }
        }
    }
}
