using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace kepmeretezo.Model
{
    public class kepmeretezoModel
    {
        public kepmeretezoModel()
        {
            Width = 100;
            Height = 100;
        }
        public int Width { get; private set; }
        public int Height { get; private set; }

        public event EventHandler<kepmeretezoEventArgs> meretChanged;
    
        public void setWidth(int numero)
        {
            if (numero >= 10 && numero <= 200)
            {
                Width = numero;
                Meret();

            }
        }
        public void setHeight(int numero)
        {
            if (numero >= 10 && numero <= 200)
            {
                Height = numero;
                Meret();
            }
        }
        public void Meret()
        {
            switch(Height * Width)
            {
                case < 2500:
                        meretChanged.Invoke(this, new kepmeretezoEventArgs("small"));
                    break;
                case < 10000:
                        meretChanged.Invoke(this, new kepmeretezoEventArgs("medium"));
                    break;
                case < 40000:
                        meretChanged.Invoke(this, new kepmeretezoEventArgs("large"));
                    break;
                default:
                    meretChanged.Invoke(this, new kepmeretezoEventArgs("custom"));
                    break;
            }
        }
    }
}
