using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GroupGMosaicCreator.Controller;
using GroupGMosaicCreator.Model;
using Microsoft.Win32;

namespace GroupGMosaicCreator.View;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private double zoomLevel = 1.0;
    private BitmapSource? colorMosaic;
    private readonly MosaicController controller = new MosaicController();

    /// <summary>
    ///     Initializes a new instance of the <see cref="MainWindow" /> class.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        

    }

    private void openButton_Click(object sender, RoutedEventArgs e)
    {
        var imageFile = selectSourceImageFile();
        if (imageFile != null)
        {
            this.controller.LoadSourceImage(imageFile);
            this.sourceImage.Source = controller.Source.Image;
            this.colorMosaic = null;
            this.outputImage.Source = null;
            this.UpdateSourceGrid();
        }
    }

    private void saveButton_Click(object sender, RoutedEventArgs e)
    {
        if (controller?.Output.Image == null)
        {
            MessageBox.Show("Please generate a mosaic before saving.");
            return;
        }

        var filename = selectSaveImageFilename();

        if (filename != null) ImageUtils.SaveImage(controller.Output.Image, filename);
    }

    private void submitPicture_Click(object sender, RoutedEventArgs e)
    {
        if (controller == null)
        {
            MessageBox.Show("Please open an image first.");
            return;
        }

        if (!int.TryParse(gridSizetxtBox.Text, out var gridSize)
            || gridSize <= 0)
        {
            MessageBox.Show("Please enter a valid grid size greater than zero.");
            return;
        }

        controller.GridSize = gridSize;
        var useTriangles = blockShapeBox.SelectedIndex == 1;
        if(this.conversionTypeBox.SelectedIndex == 0)
        {
            this.controller.GenerateSolidMosaic(useTriangles);
        }
        else if (this.conversionTypeBox.SelectedIndex == 1)
        {
            bool useEveryImage = this.useEveryImageCheckBox.IsChecked == true;
            bool preventAdjacent = this.preventAdjacentCheckBox.IsChecked == true;
            this.controller.GenerateImageMosaic(useEveryImage, preventAdjacent);
        }

        this.colorMosaic = this.controller.Output.Image;

        this.ApplyBlackAndWhite();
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

        var result = openFileDialog.ShowDialog();

        if (result == true) return openFileDialog.FileName;

        return null;
    }

    private string? selectSaveImageFilename()
    {
        var saveFileDialog = new SaveFileDialog
        {
            Title = "Save Image As",
            InitialDirectory = Environment.GetFolderPath(
                Environment.SpecialFolder.MyPictures),
            Filter = "Image Files (*.png;*.bmp;*.jpg;*.jpeg)|*.png;*.bmp;*.jpg;*.jpeg|All Files (*.*)|*.*",
            DefaultExt = ".png",
            AddExtension = true
        };

        var result = saveFileDialog.ShowDialog();

        if (result == true) return saveFileDialog.FileName;

        return null;
    }

    private void zoomInButton_Click(object sender, RoutedEventArgs e)
    {
        zoomLevel = Math.Min(zoomLevel + 0.25, 4.0);
        ApplyZoom();
    }

    private void zoomOutButton_Click(object sender, RoutedEventArgs e)
    {
        zoomLevel = Math.Max(zoomLevel - 0.25, 0.25);
        ApplyZoom();
    }

    private void displayModeBox_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (sourceScale == null ||
            outputScale == null ||
            zoomInButton == null ||
            zoomOutButton == null)
            return;
        var zoomMode = displayModeBox.SelectedIndex == 1;

        zoomInButton.IsEnabled = zoomMode;
        zoomOutButton.IsEnabled = zoomMode;

        if (!zoomMode) zoomLevel = 1.0;

        ApplyZoom();
    }

    private void ApplyZoom()
    {
        sourceScale.ScaleX = zoomLevel;
        sourceScale.ScaleY = zoomLevel;

        outputScale.ScaleX = zoomLevel;
        outputScale.ScaleY = zoomLevel;
    }

    private void UpdateSourceGrid()
    {
        if (controller.Source?.Image == null ||
            sourceImage == null)
            return;

        var original = controller.Source.Image;

        if (showGridCheckBox?.IsChecked != true ||
            !int.TryParse(gridSizetxtBox.Text, out var blockSize) ||
            blockSize <= 0)
        {
            sourceImage.Source = original;
            return;
        }

        var width = original.PixelWidth;
        var height = original.PixelHeight;
        var useTriangles = blockShapeBox.SelectedIndex == 1;

        var visual = new DrawingVisual();

        using (var dc = visual.RenderOpen())
        {
            dc.DrawImage(original, new Rect(0, 0, width, height));

            dc.PushClip(
                new RectangleGeometry(new Rect(0, 0, width, height)));

            var gridPen = new Pen(Brushes.White, 1);

            // Vertical grid lines
            for (var x = blockSize; x < width; x += blockSize)
                dc.DrawLine(
                    gridPen,
                    new Point(x, 0),
                    new Point(x, height));

            // Horizontal grid lines
            for (var y = blockSize; y < height; y += blockSize)
                dc.DrawLine(
                    gridPen,
                    new Point(0, y),
                    new Point(width, y));

            // Diagonal lines for triangle mosaics
            if (useTriangles)
                for (var y = 0; y < height; y += blockSize)
                for (var x = 0; x < width; x += blockSize)
                    dc.DrawLine(
                        gridPen,
                        new Point(x, y + blockSize),
                        new Point(x + blockSize, y));

            dc.Pop();
        }

        var gridBitmap = new RenderTargetBitmap(
            width,
            height,
            96,
            96,
            PixelFormats.Pbgra32);

        gridBitmap.Render(visual);
        gridBitmap.Freeze();

        this.sourceImage.Source = gridBitmap;
    }


    private void showGridCheckBox_Changed(
        object sender, RoutedEventArgs e)
    {
        UpdateSourceGrid();
    }

    private void gridSizetxtBox_TextChanged(
        object sender, TextChangedEventArgs e)
    {
        UpdateSourceGrid();
    }

    private void blockShapeBox_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        UpdateSourceGrid();
    }

    private void ApplyBlackAndWhite()
    {
        if (this.colorMosaic == null || this.controller == null)
        {
            return;
        }

        BitmapSource displayedMosaic = this.colorMosaic;

        if (this.blackAndWhiteCheckBox.IsChecked == true)
        {
            displayedMosaic = new FormatConvertedBitmap(
                this.colorMosaic,
                PixelFormats.Gray8,
                null,
                0);
        }

        this.outputImage.Source = displayedMosaic;
        this.controller.Output.Image = displayedMosaic;
    }
    private void blackAndWhiteCheckBox_Changed(
        object sender, RoutedEventArgs e)
    {
        this.ApplyBlackAndWhite();
    }

    private void UploadImagePallet_Click(object sender, RoutedEventArgs e)
    {
        var folderDialog = new OpenFolderDialog
        {
            Title = "Select Image Folder"
        };

        if (folderDialog.ShowDialog() == true && this.controller != null)
        {
            this.controller.Pallet.LoadImagesFromFolder(folderDialog.FolderName);
            MessageBox.Show($"Successfully loaded {this.controller.Pallet.Count()} images.");
        }
    }

    private void conversionTypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

    }

    private void viewPalletButton_Click(object sender, RoutedEventArgs e)
    {
        var palletWindow = new ImagePalletWindow(
            this.controller.Pallet.Pallet,
            tileToRemove => this.controller.Pallet.RemoveImage(tileToRemove))
        {
            Owner = this
        };
        palletWindow.ShowDialog();
    }

    private void UploadSingleImage_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select a Tile Image",
            Multiselect = false,
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        };

        if (dialog.ShowDialog() == true)
        {
            BitmapImage newTile = ImageUtils.LoadImage(dialog.FileName);
            this.controller.Pallet.Pallet.Add(new PaletteTileItem(newTile));
        }
    }

    private void clearPalletButton_Click(object sender, RoutedEventArgs e)
    {
        this.controller.Pallet.Pallet.Clear();
    }

    private void useEveryImageCheckBox_Checked(object sender, RoutedEventArgs e)
    {

    }
}