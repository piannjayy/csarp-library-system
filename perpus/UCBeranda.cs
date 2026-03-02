using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace perpus
{
    public partial class UCBeranda : UserControl
    {
        public UCBeranda()
        {
            InitializeComponent();
            label4.Text = koneksi.Model.name;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
