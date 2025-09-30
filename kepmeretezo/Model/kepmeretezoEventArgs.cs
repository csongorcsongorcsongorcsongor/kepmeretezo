using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kepmeretezo.Model
{
    public class kepmeretezoEventArgs : EventArgs
    {
        public kepmeretezoEventArgs(string meret) 
        {
            this.meret = meret;

        }

        public string meret { get; private set; }
    }
}
