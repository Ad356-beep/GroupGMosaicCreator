using System;
using System.Collections;
using System.Collections.Generic;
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
        public ImagePalletWindow(IEnumerable pallet)
        {
            InitializeComponent();
            this.ImageListView.ItemsSource = pallet;

        }


    }
}
