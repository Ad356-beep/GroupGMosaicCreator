using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model
{
    public class PaletteTileItem : INotifyPropertyChanged
    {
        private bool isSelected;

        public BitmapImage Image { get; }
        public byte AverageR { get; }
        public byte AverageG { get; }
        public byte AverageB { get; }

        public bool IsUsedInCurrentCycle { get; set; }

        public bool IsSelected
        {
            get => this.isSelected;
            set
            {
                if (this.isSelected != value)
                {
                    this.isSelected = value;
                    this.OnPropertyChanged();
                }
            }
        }

        public PaletteTileItem(BitmapImage image, bool isSelected = true)
        {
            this.Image = image;
            this.isSelected = isSelected;

            ImageUtils.GetAverageColor(image, out byte r, out byte g, out byte b);
            this.AverageR = r;
            this.AverageG = g;
            this.AverageB = b;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}