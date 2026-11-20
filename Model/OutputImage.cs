using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Imaging;

namespace GroupGMosaicCreator.Model
{
    
    public class OutputImage
    {
        public BitmapSource Image { get; set; }

        public int GridSize { get; set; }

        public OutputImage(BitmapSource image)
        {
            this.Image = image;
            this.GridSize = 0;
        }
    }
}
