using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Imaging;
using GroupGMosaicCreator.Model;

namespace GroupGMosaicCreator.Controller
{
    /// <summary>
    /// Controller class for the Mosaic application. Will generate a mosaic from a source image.
    /// </summary>
    public class MosaicController
    {
        public SourceImage Source { get; set; }

        public OutputImage Output { get; set; }

        public int GridSize
        {
            get => this.Source.GridSize;
            set
            {
                this.Source.GridSize = value;
                this.Output.GridSize = value;
            }
        }



        public MosaicController(String fileName)
        {
            this.Source = new SourceImage(fileName);
            this.Output = new OutputImage(null);
            this.GridSize = 0;
        }
    }
}
