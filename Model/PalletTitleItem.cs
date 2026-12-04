using System.ComponentModel;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model
{
    public class PaletteTileItem : INotifyPropertyChanged
    {
        private bool isSelected;

        public BitmapImage Image { get; }

        public bool IsSelected
        {
            get => this.isSelected;
            set
            {
                if (this.isSelected != value)
                {
                    this.isSelected = value;
                    this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.IsSelected)));
                }
            }
        }

        public PaletteTileItem(BitmapImage image, bool isSelected = true)
        {
            this.Image = image;
            this.isSelected = isSelected;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}