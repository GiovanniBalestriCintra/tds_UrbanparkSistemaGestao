using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark.Parts
{
    public partial class CtrCardMenu : UserControl
    {

        private string _titulo;
        private string _descricao;
        private Image _icone;

        // Evento púlico com assinatura de delegado EventHandler, que será disparado quando o card for clicado (object Sender, EventArgs e)
        public event EventHandler CardClicado;

        /// <summary>
        /// Define ou retorna o título exibido no card do menu.
        /// </summary>
        public string Titulo { get => lblTitulo.Text; set { _titulo = value; lblTitulo.Text = value; } }

        /// <summary>
        /// Define ou retorna a descrição exibida abaixo do título do card.
        /// </summary>
        public string Descricao { get => lblDescricao.Text; set { _descricao = value; lblDescricao.Text = value; } }

        /// <summary>
        /// Define ou retorna o ícone exibido no card do menu.
        /// </summary>
        public Image Icone { get => picIcone.Image; set { _icone = value; picIcone.Image = value; } }



        public CtrCardMenu()
        {
            InitializeComponent();

            Cursor = Cursors.Hand;

            this.Click += AoClicarNoCard;
            this.panel1.Click += AoClicarNoCard;
            this.lblTitulo.Click += AoClicarNoCard;
            this.lblDescricao.Click += AoClicarNoCard;
            this.picIcone.Click += AoClicarNoCard;
        }



        /// <summary>
        /// Dispara o evento CardClicado quando qualquer elemento do card for clicado.
        /// </summary>
        /// <param name="sender">Controle que recebeu o clique.</param>
        /// <param name="e">Dados do evento de clique.</param>
        private void AoClicarNoCard(object sender, EventArgs e)
        {
            // Dispara o evento CardClicado, se houver algum inscrito
            CardClicado?.Invoke(this, EventArgs.Empty);
        }

    }
}
