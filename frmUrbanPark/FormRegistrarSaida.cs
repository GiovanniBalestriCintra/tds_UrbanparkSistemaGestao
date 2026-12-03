using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using backUrbanPark.Services;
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

        private DadosSaidaVeiculo? _dados = null;
        private decimal vlrPagamento = 0;
        DateTime dataHoraSaida;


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


            // Somente leitura
            txtPlaca.ReadOnly = true;
            txtNomeCliente.ReadOnly = true;
            txtCorModelo.ReadOnly = true;
            txtVaga.ReadOnly = true;
            dtInfoDtEntrada.Enabled = false;

            AtualizarHorarioSaida();

            DateTime dataHoraSaida = dtInfoDtSaida.Value.AddHours(dtInfoHrSaida.Value.Hour).AddMinutes(dtInfoHrSaida.Value.Minute).AddSeconds(dtInfoHrSaida.Value.Second);

            CalcularDiferencaPermanencia(_dados.DataHoraEntrada, dataHoraSaida);

        }




        private void btnCancelar_Click(object sender, EventArgs e)
        {

            DialogResult = DialogResult.Cancel;

        }

        private void btnAtualizarHora_Click(object sender, EventArgs e)
        {
            AtualizarHorarioSaida();
        }




        private void AtualizarHorarioSaida()
        {
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);
        }



        private void CalcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;


            int qtdHoras = diferenca.Hours;
            int qtdMinutos = diferenca.Minutes;
            int qtdDias = diferenca.Days;


            vlrPagamento = TarifaService.CalcularPagamento(qtdDias, qtdHoras, qtdMinutos);



            if (qtdDias >= 1)
            {
                txtInfoTempoPermanencia.Text = $"{qtdDias.ToString()} {(qtdDias > 1 ? "dias" : "dia")} , {qtdHoras:D2}h : {qtdMinutos:D2}min";
            }
            else
            {
                txtInfoTempoPermanencia.Text = $"{qtdHoras:D2}:{qtdMinutos:D2} Horas";
            }

            txtValorAPagar.Text = vlrPagamento.ToString("C2");


        }

        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {

            if (_dados == null)
            {
                MessageBox.Show("Movimentação não encontrada!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                return;

            }

            bool sucesso = SaidaVeiculoRepository.RegistrarSaida(_dados.IdMovimentacao, dataHoraSaida, vlrPagamento);

            if (sucesso)
            {
                MessageBox.Show("Movimentação registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
        }
    }
}
