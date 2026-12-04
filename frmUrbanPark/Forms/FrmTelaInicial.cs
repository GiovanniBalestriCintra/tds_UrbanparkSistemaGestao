using frmUrbanPark.Parts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark.Forms
{
    public partial class FrmTelaInicial : Form
    {
        public FrmTelaInicial()
        {
            InitializeComponent();


            ctrCadastrarCliente.Titulo = "Clientes";
            ctrCadastrarCliente.Descricao = "Cadastre e gerencie os clientes.";

            ctrCadastrarVeiculo.Titulo = "Veículos";
            ctrCadastrarVeiculo.Descricao = "Cadastre e gerencie os veículos.";

            ctrVagas.Titulo = "Vagas";
            ctrVagas.Descricao = "Consulte as vagas disponíveis.";


            ctrCadastrarCliente.Icone = Properties.Resources.icoAddCliente;
            ctrCadastrarVeiculo.Icone = Properties.Resources.icoAddCar;
            ctrVagas.Icone = Properties.Resources.icoVaga;

        }

    }
}
