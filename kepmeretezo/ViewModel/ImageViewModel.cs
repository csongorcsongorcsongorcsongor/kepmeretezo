using kepmeretezo.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace kepmeretezo.ViewModel
{
    public class ImageViewModel : viewmodelbase
    {
        private kepmeretezoModel model;

        public string Size { get; private set; }

        public ImageViewModel(kepmeretezoModel model)
        {
            this.model = model;
            model.meretChanged += Model_meretChanged;

        }

        private void Model_meretChanged(object? sender, kepmeretezoEventArgs e)
        {
            Size = e.meret;
            OnPropertyChanged(nameof(Size));
        }

        public int Width
        {
            get { return model.Width; }
            set
            {
                if (model.Width != value)
                {
                    model.setWidth(value);
                    OnPropertyChanged(nameof(Width));

                }
            }
        }
        public int Height
        {
            get { return model.Height; }
            set
            {
                if (model.Height != value)
                {
                    model.setHeight(value);
                    OnPropertyChanged(nameof(Height));

                }
            }
        }
    }
}
