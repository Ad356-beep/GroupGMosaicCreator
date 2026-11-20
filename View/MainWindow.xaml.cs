using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GroupGMosaicCreator.Controller;
using Microsoft.Win32;

namespace GroupGMosaicCreator.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MosaicController controller;
        
        /// <summary>
        /// Initializes a new instance of the <see cref="MainWindow"/> class.
        /// </summary>
        public MainWindow()
        {
            this.InitializeComponent();
        }

        private void openButton_Click(object sender, RoutedEventArgs e)
        {
            var imageFile = this.selectSourceImageFile();
            if (imageFile != null)
            {
                this.controller = new MosaicController(imageFile);
                this.sourceImage.Source = this.controller.Source.Image;
            }
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void submitPicture_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(this.gridSizetxtBox.Text, out int gridSize))
            {
                this.controller.GridSize = gridSize;
            }
        }

        private string? selectSourceImageFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select an Image",
                InitialDirectory = Environment.GetFolderPath(
                    Environment.SpecialFolder.MyPictures),
                Filter = "Image Files (*.png;*.bmp)|*.png;*.bmp"
            };

            bool? result = openFileDialog.ShowDialog();

            if (result == true)
            {
                return openFileDialog.FileName;
            }

            return null;
        }
    }
}
