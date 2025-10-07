using KaixoDLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KaixoForms
{
    public partial class btnKaixo : Form
    {
        public btnKaixo()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Kaixo kaixo = new Kaixo();
            MessageBox.Show(kaixo.MezuaIkusi());
        }
    }
}
