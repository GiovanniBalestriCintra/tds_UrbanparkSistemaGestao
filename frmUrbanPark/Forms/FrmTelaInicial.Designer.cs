namespace frmUrbanPark.Forms
{
    partial class FrmTelaInicial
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
            ctrCadastrarCliente = new frmUrbanPark.Parts.CtrCardMenu();
            ctrCadastrarVeiculo = new frmUrbanPark.Parts.CtrCardMenu();
            ctrVagas = new frmUrbanPark.Parts.CtrCardMenu();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ctrCadastrarCliente
            // 
            ctrCadastrarCliente.BorderStyle = BorderStyle.FixedSingle;
            ctrCadastrarCliente.Descricao = "Descriçao";
            ctrCadastrarCliente.Icone = null;
            ctrCadastrarCliente.Location = new Point(46, 204);
            ctrCadastrarCliente.Name = "ctrCadastrarCliente";
            ctrCadastrarCliente.Size = new Size(180, 150);
            ctrCadastrarCliente.TabIndex = 0;
            ctrCadastrarCliente.Titulo = "Titulo";
            // 
            // ctrCadastrarVeiculo
            // 
            ctrCadastrarVeiculo.BorderStyle = BorderStyle.FixedSingle;
            ctrCadastrarVeiculo.Descricao = "Descriçao";
            ctrCadastrarVeiculo.Icone = null;
            ctrCadastrarVeiculo.Location = new Point(311, 204);
            ctrCadastrarVeiculo.Name = "ctrCadastrarVeiculo";
            ctrCadastrarVeiculo.Size = new Size(180, 150);
            ctrCadastrarVeiculo.TabIndex = 1;
            ctrCadastrarVeiculo.Titulo = "Titulo";
            // 
            // ctrVagas
            // 
            ctrVagas.BorderStyle = BorderStyle.FixedSingle;
            ctrVagas.Descricao = "Descriçao";
            ctrVagas.Icone = null;
            ctrVagas.Location = new Point(554, 204);
            ctrVagas.Name = "ctrVagas";
            ctrVagas.Size = new Size(180, 150);
            ctrVagas.TabIndex = 2;
            ctrVagas.Titulo = "Titulo";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = Properties.Resources.bannerTelaInicial;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 75);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(12, 89);
            label1.Name = "label1";
            label1.Size = new Size(196, 21);
            label1.TabIndex = 4;
            label1.Text = "Bem-vindo ao UrbanPark!";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(14, 110);
            label2.Name = "label2";
            label2.Size = new Size(445, 15);
            label2.TabIndex = 5;
            label2.Text = "Selecione uma das opções abaixo para iniciar o gerenciamento do estacionamento.";
            // 
            // FrmTelaInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(ctrVagas);
            Controls.Add(ctrCadastrarVeiculo);
            Controls.Add(ctrCadastrarCliente);
            Name = "FrmTelaInicial";
            Text = "FrmTelaInicial";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Parts.CtrCardMenu ctrCadastrarCliente;
        private Parts.CtrCardMenu ctrCadastrarVeiculo;
        private Parts.CtrCardMenu ctrVagas;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
    }
}