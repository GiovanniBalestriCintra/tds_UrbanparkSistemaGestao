using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark
{
    public partial class FrmRegistrarSaida : Form
    {
        private string _numVaga;
        private int _idVaga;


        public FrmRegistrarSaida()
        {
            InitializeComponent();
        }

        public FrmRegistrarSaida(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;
        }

        private void FrmRegistrarSaida_Load(object sender, EventArgs e)
        {

        }

    }
}
