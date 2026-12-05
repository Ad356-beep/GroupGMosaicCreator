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
public partial class MainWindow
{
    #region Constructors

    /// <summary>
    ///     Initializes a new instance of the <see cref="MainWindow" /> class.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }

    #endregion

    #region Fields

    private double _zoomLevel = 1.0;
    private BitmapSource? _colorMosaic;
    private readonly MosaicController? _controller = new();

    #endregion

    #region Methods

    private void openButton_Click(object sender, RoutedEventArgs e)
    {
        var imageFile = SelectSourceImageFile();
        if (imageFile != null)
        {
            _controller?.LoadSourceImage(imageFile);
            SourceImage.Source = _controller?.Source?.Image;
            _colorMosaic = null;
            OutputImage.Source = null;
            UpdateSourceGrid();
        }
    }

    private void saveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_controller?.Output?.Image == null)
        {
            MessageBox.Show("Please generate a mosaic before saving.");
            return;
        }

        var filename = SelectSaveImageFilename();

        if (filename != null) ImageUtils.SaveImage(_controller.Output.Image, filename);
    }

    private void submitPicture_Click(object sender, RoutedEventArgs e)
    {
        if (_controller == null)
        {
            MessageBox.Show("Please open an image first.");
            return;
        }

        if (!int.TryParse(GridSizetxtBox.Text, out var gridSize)
            || gridSize <= 0)
        {
            MessageBox.Show("Please enter a valid grid size greater than zero.");
            return;
        }

        _controller.GridSize = gridSize;
        var useTriangles = BlockShapeBox.SelectedIndex == 1;
        if (ConversionTypeBox.SelectedIndex == 0)
        {
            _controller.GenerateSolidMosaic(useTriangles);
        }
        else if (ConversionTypeBox.SelectedIndex == 1)
        {
            var useEveryImage = UseEveryImageCheckBox.IsChecked == true;
            var preventAdjacent = PreventAdjacentCheckBox.IsChecked == true;
            _controller.GenerateImageMosaic(useEveryImage, preventAdjacent);
        }

        _colorMosaic = _controller?.Output?.Image;

        ApplyBlackAndWhite();
    }

    private string? SelectSourceImageFile()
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

    private string? SelectSaveImageFilename()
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
        _zoomLevel = Math.Min(_zoomLevel + 0.25, 4.0);
        ApplyZoom();
    }

    private void zoomOutButton_Click(object sender, RoutedEventArgs e)
    {
        _zoomLevel = Math.Max(_zoomLevel - 0.25, 0.25);
        ApplyZoom();
    }

    private void displayModeBox_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (SourceScale == null ||
            OutputScale == null ||
            ZoomInButton == null ||
            ZoomOutButton == null)
            return;

        var zoomMode = DisplayModeBox.SelectedIndex == 1;

        ZoomInButton.IsEnabled = zoomMode;
        ZoomOutButton.IsEnabled = zoomMode;

        if (!zoomMode) _zoomLevel = 1.0;

        ApplyZoom();
    }

    private void ApplyZoom()
    {
        SourceScale.ScaleX = _zoomLevel;
        SourceScale.ScaleY = _zoomLevel;

        OutputScale.ScaleX = _zoomLevel;
        OutputScale.ScaleY = _zoomLevel;
    }

    private void UpdateSourceGrid()
    {
        if (_controller?.Source?.Image == null ||
            SourceImage == null)
            return;

        var original = _controller?.Source?.Image;

        if (ShowGridCheckBox?.IsChecked != true ||
            !int.TryParse(GridSizetxtBox.Text, out var blockSize) ||
            blockSize <= 0)
        {
            SourceImage.Source = original;
            return;
        }

        if (original == null) return;

        var width = original.PixelWidth;
        var height = original.PixelHeight;
        var useTriangles = BlockShapeBox.SelectedIndex == 1;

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

        SourceImage.Source = gridBitmap;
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

    private void ApplyBlackAndWhite()
    {
        if (_colorMosaic == null) return;

        var displayedMosaic = _colorMosaic;

        if (BlackAndWhiteCheckBox.IsChecked == true)
            displayedMosaic = new FormatConvertedBitmap(
                _colorMosaic,
                PixelFormats.Gray8,
                null,
                0);

        OutputImage.Source = displayedMosaic;
        _controller?.Output?.Image = displayedMosaic;
    }

    private void blackAndWhiteCheckBox_Changed(
        object sender, RoutedEventArgs e)
    {
        ApplyBlackAndWhite();
    }

    private void UploadImagePallet_Click(object sender, RoutedEventArgs e)
    {
        var folderDialog = new OpenFolderDialog
        {
            Title = "Select Image Folder"
        };

        if (folderDialog.ShowDialog() == true)
        {
            _controller?.Pallet?.LoadImagesFromFolder(folderDialog.FolderName);
            MessageBox.Show($"Successfully loaded {_controller?.Pallet?.Count()} images.");
        }
    }

    private void conversionTypeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
    }

    private void viewPalletButton_Click(object sender, RoutedEventArgs e)
    {
        if (_controller?.Pallet == null) return;

        var palletWindow = new ImagePalletWindow(
            _controller.Pallet.Pallet,
            tileToRemove => _controller?.Pallet?.RemoveImage(tileToRemove))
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
            var newTile = ImageUtils.LoadImage(dialog.FileName);
            _controller?.Pallet?.Pallet.Add(new PaletteTileItem(newTile));
        }
    }

    private void clearPalletButton_Click(object sender, RoutedEventArgs e)
    {
        _controller?.Pallet?.Pallet.Clear();
    }

    private void useEveryImageCheckBox_Checked(object sender, RoutedEventArgs e)
    {
    }

    #endregion
}