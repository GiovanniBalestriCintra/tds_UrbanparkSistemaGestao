using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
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
        private DadosSaidaVeiculo? _dados;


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

            _dados = SaidaVeiculoRepository.BuscarMovimentacaoAbertaPorIdVaga(_idVaga);

            if (_dados == null)
            {
                MessageBox.Show("Não há veículo estacionado nesta vaga.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            // Dados do veículo
            txtPlaca.Text = _dados.Placa;
            txtNomeCliente.Text = _dados.NomeCliente;
            txtCorModelo.Text = $"{_dados.Cor}/{_dados.Modelo}";
            txtVaga.Text = _dados.NumeroVaga.ToString();

            // Movimentação
            dtInfoDtEntrada.Value = _dados.DataHoraEntrada;
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);

            // Somente leitura
            txtPlaca.ReadOnly = true;
            txtNomeCliente.ReadOnly = true;
            txtCorModelo.ReadOnly = true;
            txtVaga.ReadOnly = true;
            dtInfoDtEntrada.Enabled = false;


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

            DialogResult = DialogResult.Cancel;

        }
    }
}
