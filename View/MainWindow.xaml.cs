using GroupGMosaicCreator.Controller;
using GroupGMosaicCreator.Model;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;

namespace GroupGMosaicCreator.View;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private MosaicController controller;
    private double zoomLevel = 1.0;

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
            controller = new MosaicController(imageFile);
            sourceImage.Source = controller.Source.Image;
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
        if (this.controller == null)
        {
            MessageBox.Show("Please open an image first.");
            return;
        }

        if (!int.TryParse(this.gridSizetxtBox.Text, out int gridSize)
            || gridSize <= 0)
        {
            MessageBox.Show("Please enter a valid grid size greater than zero.");
            return;
        }

        this.controller.GridSize = gridSize;
        this.controller.GenerateSolidMosaic();
        this.outputImage.Source = this.controller.Output.Image;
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
        this.zoomLevel = Math.Min(this.zoomLevel + 0.25, 4.0);
        this.ApplyZoom();
    }

    private void zoomOutButton_Click(object sender, RoutedEventArgs e)
    {
        this.zoomLevel = Math.Max(this.zoomLevel - 0.25, 0.25);
        this.ApplyZoom();
    }

    private void displayModeBox_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        if (this.sourceScale == null || 
            this.outputScale == null ||
            this.zoomInButton == null ||
            this.zoomOutButton == null)
        {
            return;
        }
        bool zoomMode = this.displayModeBox.SelectedIndex == 1;

        this.zoomInButton.IsEnabled = zoomMode;
        this.zoomOutButton.IsEnabled = zoomMode;

        if (!zoomMode)
        {
            this.zoomLevel = 1.0;
        }

        this.ApplyZoom();
    }

    private void ApplyZoom()
    {
        this.sourceScale.ScaleX = this.zoomLevel;
        this.sourceScale.ScaleY = this.zoomLevel;

        this.outputScale.ScaleX = this.zoomLevel;
        this.outputScale.ScaleY = this.zoomLevel;
    }

}