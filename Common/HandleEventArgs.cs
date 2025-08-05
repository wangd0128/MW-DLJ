using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MXSDC2023.Common
{
    public class HandleEventArgs : EventArgs
    {
        public bool IsHandle { get; set; } = false;
    }
}
