using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaEscolar
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnBienvenido_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Es la pantalla principal");
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}
