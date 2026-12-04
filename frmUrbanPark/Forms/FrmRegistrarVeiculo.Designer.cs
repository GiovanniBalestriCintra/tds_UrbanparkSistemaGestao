namespace frmUrbanPark
{
    partial class FrmRegistrarVeiculo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCancelar = new Button();
            panel1 = new Panel();
            btnRegistrarEntrada = new Button();
            pictureBox1 = new PictureBox();
            txtModelo = new TextBox();
            txtPlaca = new TextBox();
            lblModelo = new Label();
            lblPlaca = new Label();
            gbDadosDoVeiculo = new GroupBox();
            lblCor = new Label();
            txtCor = new TextBox();
            lblCliente = new Label();
            txtCliente = new TextBox();
            groupBox1 = new GroupBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gbDadosDoVeiculo.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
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
            // 
            // panel1
            // 
            panel1.Controls.Add(btnRegistrarEntrada);
            panel1.Controls.Add(btnCancelar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 400);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 50);
            panel1.TabIndex = 13;
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.FromArgb(223, 247, 231);
            btnRegistrarEntrada.Image = Properties.Resources.icoConfirmado;
            btnRegistrarEntrada.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarEntrada.Location = new Point(526, 15);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(148, 23);
            btnRegistrarEntrada.TabIndex = 4;
            btnRegistrarEntrada.Text = "Registrar Entrada";
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = Properties.Resources.bannerCadastrarVeiculo;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 75);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // txtModelo
            // 
            txtModelo.Location = new Point(69, 56);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(281, 27);
            txtModelo.TabIndex = 2;
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(69, 23);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(281, 27);
            txtPlaca.TabIndex = 2;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new Font("Segoe UI", 9.75F);
            lblModelo.ForeColor = SystemColors.Desktop;
            lblModelo.Location = new Point(11, 61);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new Size(57, 17);
            lblModelo.TabIndex = 1;
            lblModelo.Text = "Modelo:";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Font = new Font("Segoe UI", 9.75F);
            lblPlaca.ForeColor = SystemColors.Desktop;
            lblPlaca.Location = new Point(11, 28);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(41, 17);
            lblPlaca.TabIndex = 0;
            lblPlaca.Text = "Placa:";
            // 
            // gbDadosDoVeiculo
            // 
            gbDadosDoVeiculo.Controls.Add(txtCor);
            gbDadosDoVeiculo.Controls.Add(txtModelo);
            gbDadosDoVeiculo.Controls.Add(txtPlaca);
            gbDadosDoVeiculo.Controls.Add(lblCor);
            gbDadosDoVeiculo.Controls.Add(lblModelo);
            gbDadosDoVeiculo.Controls.Add(lblPlaca);
            gbDadosDoVeiculo.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDadosDoVeiculo.ForeColor = SystemColors.HotTrack;
            gbDadosDoVeiculo.Location = new Point(23, 104);
            gbDadosDoVeiculo.Name = "gbDadosDoVeiculo";
            gbDadosDoVeiculo.Size = new Size(765, 134);
            gbDadosDoVeiculo.TabIndex = 9;
            gbDadosDoVeiculo.TabStop = false;
            gbDadosDoVeiculo.Text = "Dados do Veículo";
            // 
            // lblCor
            // 
            lblCor.AutoSize = true;
            lblCor.Font = new Font("Segoe UI", 9.75F);
            lblCor.ForeColor = SystemColors.Desktop;
            lblCor.Location = new Point(11, 96);
            lblCor.Name = "lblCor";
            lblCor.Size = new Size(32, 17);
            lblCor.TabIndex = 1;
            lblCor.Text = "Cor:";
            // 
            // txtCor
            // 
            txtCor.Location = new Point(69, 91);
            txtCor.Name = "txtCor";
            txtCor.Size = new Size(281, 27);
            txtCor.TabIndex = 2;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.75F);
            lblCliente.ForeColor = SystemColors.Desktop;
            lblCliente.Location = new Point(11, 41);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(50, 17);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente:";
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(69, 36);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(281, 27);
            txtCliente.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCliente);
            groupBox1.Controls.Add(lblCliente);
            groupBox1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = SystemColors.HotTrack;
            groupBox1.Location = new Point(23, 263);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(765, 89);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Dados do Veículo";
            // 
            // FrmRegistrarVeiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(gbDadosDoVeiculo);
            Name = "FrmRegistrarVeiculo";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gbDadosDoVeiculo.ResumeLayout(false);
            gbDadosDoVeiculo.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCancelar;
        private Panel panel1;
        private Button btnRegistrarEntrada;
        private PictureBox pictureBox1;
        private TextBox txtModelo;
        private TextBox txtPlaca;
        private Label lblModelo;
        private Label lblPlaca;
        private GroupBox gbDadosDoVeiculo;
        private TextBox txtCor;
        private Label lblCor;
        private Label lblCliente;
        private TextBox txtCliente;
        private GroupBox groupBox1;
    }
}
