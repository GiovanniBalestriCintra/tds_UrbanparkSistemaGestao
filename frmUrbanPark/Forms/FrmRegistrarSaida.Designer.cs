namespace frmUrbanPark
{
    partial class FrmRegistrarSaida
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistrarSaida));
            panel1 = new Panel();
            btnRegistrarSaida = new Button();
            btnCancelar = new Button();
            lblCorModelo = new Label();
            lblCliente = new Label();
            dtInfoDtSaida = new DateTimePicker();
            txtCorModelo = new TextBox();
            txtNomeCliente = new TextBox();
            lblDataSaida = new Label();
            grpMovimentacao = new GroupBox();
            btnAtualizarHora = new Button();
            grpCalculo = new GroupBox();
            txtInfoTarifa = new TextBox();
            txtInfoTempoPermanencia = new TextBox();
            lblTarifaVigente = new Label();
            lblTempoPermanencia = new Label();
            panel2 = new Panel();
            txtValorAPagar = new TextBox();
            lblValorPagar = new Label();
            dtInfoDtEntrada = new DateTimePicker();
            dtInfoHrSaida = new DateTimePicker();
            lblDataHoraEntrada = new Label();
            lblHoraSaida = new Label();
            grpDadosVeiculo = new GroupBox();
            txtVaga = new TextBox();
            textBox4 = new TextBox();
            txtPlaca = new TextBox();
            lblVaga = new Label();
            lblPlaca = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            panel2.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnRegistrarSaida);
            panel1.Controls.Add(btnCancelar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 400);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 50);
            panel1.TabIndex = 12;
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.FromArgb(223, 247, 231);
            btnRegistrarSaida.Image = Properties.Resources.icoConfirmado;
            btnRegistrarSaida.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarSaida.Location = new Point(526, 15);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(148, 23);
            btnRegistrarSaida.TabIndex = 4;
            btnRegistrarSaida.Text = "Registrar Saida";
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            btnRegistrarSaida.Click += btnRegistrarSaida_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(254, 224, 221);
            btnCancelar.Image = Properties.Resources.IcoCancelar;
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(680, 15);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(108, 23);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblCorModelo
            // 
            lblCorModelo.AutoSize = true;
            lblCorModelo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCorModelo.ForeColor = SystemColors.Desktop;
            lblCorModelo.Location = new Point(10, 104);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(91, 17);
            lblCorModelo.TabIndex = 0;
            lblCorModelo.Text = "Cor / Modelo:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = SystemColors.Desktop;
            lblCliente.Location = new Point(10, 32);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(52, 17);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // dtInfoDtSaida
            // 
            dtInfoDtSaida.CustomFormat = "HH:mm";
            dtInfoDtSaida.Font = new Font("Microsoft Sans Serif", 8.25F);
            dtInfoDtSaida.Format = DateTimePickerFormat.Short;
            dtInfoDtSaida.Location = new Point(118, 64);
            dtInfoDtSaida.Name = "dtInfoDtSaida";
            dtInfoDtSaida.ShowUpDown = true;
            dtInfoDtSaida.Size = new Size(90, 20);
            dtInfoDtSaida.TabIndex = 3;
            // 
            // txtCorModelo
            // 
            txtCorModelo.BackColor = SystemColors.ScrollBar;
            txtCorModelo.Location = new Point(112, 101);
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(200, 25);
            txtCorModelo.TabIndex = 1;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.BackColor = SystemColors.ScrollBar;
            txtNomeCliente.Location = new Point(112, 29);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(200, 25);
            txtNomeCliente.TabIndex = 1;
            // 
            // lblDataSaida
            // 
            lblDataSaida.AutoSize = true;
            lblDataSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataSaida.ForeColor = SystemColors.Desktop;
            lblDataSaida.Location = new Point(8, 63);
            lblDataSaida.Name = "lblDataSaida";
            lblDataSaida.Size = new Size(94, 17);
            lblDataSaida.TabIndex = 0;
            lblDataSaida.Text = "Data de Saída:";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(btnAtualizarHora);
            grpMovimentacao.Controls.Add(grpCalculo);
            grpMovimentacao.Controls.Add(dtInfoDtEntrada);
            grpMovimentacao.Controls.Add(dtInfoHrSaida);
            grpMovimentacao.Controls.Add(dtInfoDtSaida);
            grpMovimentacao.Controls.Add(lblDataHoraEntrada);
            grpMovimentacao.Controls.Add(lblHoraSaida);
            grpMovimentacao.Controls.Add(lblDataSaida);
            grpMovimentacao.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = SystemColors.HotTrack;
            grpMovimentacao.Location = new Point(353, 102);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(424, 274);
            grpMovimentacao.TabIndex = 9;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // btnAtualizarHora
            // 
            btnAtualizarHora.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAtualizarHora.Location = new Point(214, 90);
            btnAtualizarHora.Name = "btnAtualizarHora";
            btnAtualizarHora.Size = new Size(67, 20);
            btnAtualizarHora.TabIndex = 6;
            btnAtualizarHora.Text = "Atualizar";
            btnAtualizarHora.UseVisualStyleBackColor = true;
            btnAtualizarHora.Click += btnAtualizarHora_Click;
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(txtInfoTarifa);
            grpCalculo.Controls.Add(txtInfoTempoPermanencia);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.Controls.Add(panel2);
            grpCalculo.ForeColor = SystemColors.HotTrack;
            grpCalculo.Location = new Point(0, 125);
            grpCalculo.Margin = new Padding(3, 2, 3, 2);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Padding = new Padding(3, 2, 3, 2);
            grpCalculo.Size = new Size(424, 149);
            grpCalculo.TabIndex = 5;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cálculo do Estacionamento";
            // 
            // txtInfoTarifa
            // 
            txtInfoTarifa.BackColor = SystemColors.ScrollBar;
            txtInfoTarifa.ForeColor = SystemColors.ScrollBar;
            txtInfoTarifa.Location = new Point(189, 54);
            txtInfoTarifa.Margin = new Padding(3, 2, 3, 2);
            txtInfoTarifa.Name = "txtInfoTarifa";
            txtInfoTarifa.ReadOnly = true;
            txtInfoTarifa.Size = new Size(184, 25);
            txtInfoTarifa.TabIndex = 1;
            // 
            // txtInfoTempoPermanencia
            // 
            txtInfoTempoPermanencia.BackColor = SystemColors.ScrollBar;
            txtInfoTempoPermanencia.ForeColor = SystemColors.Desktop;
            txtInfoTempoPermanencia.Location = new Point(189, 24);
            txtInfoTempoPermanencia.Margin = new Padding(3, 2, 3, 2);
            txtInfoTempoPermanencia.Name = "txtInfoTempoPermanencia";
            txtInfoTempoPermanencia.ReadOnly = true;
            txtInfoTempoPermanencia.Size = new Size(184, 25);
            txtInfoTempoPermanencia.TabIndex = 1;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = SystemColors.Desktop;
            lblTarifaVigente.Location = new Point(6, 54);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(93, 17);
            lblTarifaVigente.TabIndex = 0;
            lblTarifaVigente.Text = "Tarifa Vigente:";
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTempoPermanencia.ForeColor = SystemColors.Desktop;
            lblTempoPermanencia.Location = new Point(5, 23);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(153, 17);
            lblTempoPermanencia.TabIndex = 0;
            lblTempoPermanencia.Text = "Tempo de Permanência:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(223, 247, 231);
            panel2.Controls.Add(txtValorAPagar);
            panel2.Controls.Add(lblValorPagar);
            panel2.Location = new Point(10, 102);
            panel2.Name = "panel2";
            panel2.Size = new Size(410, 41);
            panel2.TabIndex = 4;
            // 
            // txtValorAPagar
            // 
            txtValorAPagar.BackColor = Color.FromArgb(223, 247, 231);
            txtValorAPagar.BorderStyle = BorderStyle.None;
            txtValorAPagar.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtValorAPagar.ForeColor = Color.Green;
            txtValorAPagar.Location = new Point(137, 3);
            txtValorAPagar.Multiline = true;
            txtValorAPagar.Name = "txtValorAPagar";
            txtValorAPagar.ReadOnly = true;
            txtValorAPagar.Size = new Size(273, 35);
            txtValorAPagar.TabIndex = 4;
            txtValorAPagar.Text = "R$0,00";
            txtValorAPagar.TextAlign = HorizontalAlignment.Right;
            // 
            // lblValorPagar
            // 
            lblValorPagar.AutoSize = true;
            lblValorPagar.BackColor = Color.FromArgb(223, 247, 231);
            lblValorPagar.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorPagar.ForeColor = SystemColors.Desktop;
            lblValorPagar.Location = new Point(1, 8);
            lblValorPagar.Name = "lblValorPagar";
            lblValorPagar.Size = new Size(130, 25);
            lblValorPagar.TabIndex = 3;
            lblValorPagar.Text = "Valor a Pagar:";
            // 
            // dtInfoDtEntrada
            // 
            dtInfoDtEntrada.CustomFormat = "dd/MM/yyyy HH:mm";
            dtInfoDtEntrada.Font = new Font("Microsoft Sans Serif", 8.25F);
            dtInfoDtEntrada.Format = DateTimePickerFormat.Custom;
            dtInfoDtEntrada.Location = new Point(173, 31);
            dtInfoDtEntrada.Name = "dtInfoDtEntrada";
            dtInfoDtEntrada.Size = new Size(169, 20);
            dtInfoDtEntrada.TabIndex = 4;
            // 
            // dtInfoHrSaida
            // 
            dtInfoHrSaida.CustomFormat = "HH:mm";
            dtInfoHrSaida.Font = new Font("Microsoft Sans Serif", 8.25F);
            dtInfoHrSaida.Format = DateTimePickerFormat.Custom;
            dtInfoHrSaida.Location = new Point(118, 90);
            dtInfoHrSaida.Name = "dtInfoHrSaida";
            dtInfoHrSaida.ShowUpDown = true;
            dtInfoHrSaida.Size = new Size(90, 20);
            dtInfoHrSaida.TabIndex = 3;
            // 
            // lblDataHoraEntrada
            // 
            lblDataHoraEntrada.AutoSize = true;
            lblDataHoraEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataHoraEntrada.ForeColor = SystemColors.Desktop;
            lblDataHoraEntrada.Location = new Point(10, 31);
            lblDataHoraEntrada.Name = "lblDataHoraEntrada";
            lblDataHoraEntrada.Size = new Size(152, 17);
            lblDataHoraEntrada.TabIndex = 0;
            lblDataHoraEntrada.Text = "Data / Hora de Entrada:";
            // 
            // lblHoraSaida
            // 
            lblHoraSaida.AutoSize = true;
            lblHoraSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraSaida.ForeColor = SystemColors.Desktop;
            lblHoraSaida.Location = new Point(9, 90);
            lblHoraSaida.Name = "lblHoraSaida";
            lblHoraSaida.Size = new Size(96, 17);
            lblHoraSaida.TabIndex = 0;
            lblHoraSaida.Text = "Hora de Saída:";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(txtVaga);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(textBox4);
            grpDadosVeiculo.Controls.Add(txtPlaca);
            grpDadosVeiculo.Controls.Add(lblVaga);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(lblPlaca);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = SystemColors.HotTrack;
            grpDadosVeiculo.Location = new Point(20, 102);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(327, 186);
            grpDadosVeiculo.TabIndex = 10;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados do Veículo";
            // 
            // txtVaga
            // 
            txtVaga.BackColor = SystemColors.ScrollBar;
            txtVaga.Location = new Point(112, 137);
            txtVaga.Name = "txtVaga";
            txtVaga.Size = new Size(73, 25);
            txtVaga.TabIndex = 1;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(506, 146);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(200, 25);
            textBox4.TabIndex = 1;
            // 
            // txtPlaca
            // 
            txtPlaca.BackColor = SystemColors.ScrollBar;
            txtPlaca.Location = new Point(112, 65);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(200, 25);
            txtPlaca.TabIndex = 1;
            // 
            // lblVaga
            // 
            lblVaga.AutoSize = true;
            lblVaga.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVaga.ForeColor = SystemColors.Desktop;
            lblVaga.Location = new Point(10, 140);
            lblVaga.Name = "lblVaga";
            lblVaga.Size = new Size(40, 17);
            lblVaga.TabIndex = 0;
            lblVaga.Text = "Vaga:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlaca.ForeColor = SystemColors.Desktop;
            lblPlaca.Location = new Point(10, 67);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(42, 17);
            lblPlaca.TabIndex = 0;
            lblPlaca.Text = "Placa:";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = Properties.Resources.bannerRegistrarSaidaVeiculo;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // FrmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmRegistrarSaida";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormRegistrarSaida";
            Load += FrmRegistrarSaida_Load;
            panel1.ResumeLayout(false);
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnRegistrarSaida;
        private Button btnCancelar;
        private Label lblCorModelo;
        private Label lblCliente;
        private DateTimePicker dtInfoDtSaida;
        private TextBox txtCorModelo;
        private TextBox txtNomeCliente;
        private Label lblDataSaida;
        private GroupBox grpMovimentacao;
        private GroupBox grpDadosVeiculo;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private DateTimePicker dtInfoDtEntrada;
        private Label lblDataHoraEntrada;
        private TextBox txtVaga;
        private Label lblVaga;
        private DateTimePicker dtInfoHrSaida;
        private Label lblHoraSaida;
        private GroupBox grpCalculo;
        private Label lblTempoPermanencia;
        private Label lblTarifaVigente;
        private TextBox textBox4;
        private TextBox txtInfoTempoPermanencia;
        private TextBox txtInfoTarifa;
        private Label lblValorPagar;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Button btnAtualizarHora;
        private TextBox txtValorAPagar;
    }
}