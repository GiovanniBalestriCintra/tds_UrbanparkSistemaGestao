namespace frmUrbanPark.Forms
{
    partial class FrmRegistrarCliente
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
            gbDadosPessoais = new GroupBox();
            txtCPF = new TextBox();
            txtNome = new TextBox();
            lblCPF = new Label();
            lblNome = new Label();
            gbContato = new GroupBox();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txTelefone = new TextBox();
            lblTelefone = new Label();
            pictureBox1 = new PictureBox();
            gpMovimentacao = new GroupBox();
            dtDtCadastro = new DateTimePicker();
            label1 = new Label();
            lblDtCadastro = new Label();
            panel1 = new Panel();
            btnRegistrarEntrada = new Button();
            btnCancelar = new Button();
            gbDadosPessoais.SuspendLayout();
            gbContato.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gpMovimentacao.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // gbDadosPessoais
            // 
            gbDadosPessoais.Controls.Add(txtCPF);
            gbDadosPessoais.Controls.Add(txtNome);
            gbDadosPessoais.Controls.Add(lblCPF);
            gbDadosPessoais.Controls.Add(lblNome);
            gbDadosPessoais.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbDadosPessoais.ForeColor = SystemColors.HotTrack;
            gbDadosPessoais.Location = new Point(23, 104);
            gbDadosPessoais.Name = "gbDadosPessoais";
            gbDadosPessoais.Size = new Size(756, 103);
            gbDadosPessoais.TabIndex = 1;
            gbDadosPessoais.TabStop = false;
            gbDadosPessoais.Text = "Dados Pessoais";
            // 
            // txtCPF
            // 
            txtCPF.Location = new Point(64, 56);
            txtCPF.Name = "txtCPF";
            txtCPF.Size = new Size(281, 27);
            txtCPF.TabIndex = 2;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(64, 23);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(281, 27);
            txtNome.TabIndex = 2;
            // 
            // lblCPF
            // 
            lblCPF.AutoSize = true;
            lblCPF.Font = new Font("Segoe UI", 9.75F);
            lblCPF.ForeColor = SystemColors.Desktop;
            lblCPF.Location = new Point(11, 61);
            lblCPF.Name = "lblCPF";
            lblCPF.Size = new Size(32, 17);
            lblCPF.TabIndex = 1;
            lblCPF.Text = "CPF:";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 9.75F);
            lblNome.ForeColor = SystemColors.Desktop;
            lblNome.Location = new Point(11, 28);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(47, 17);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // gbContato
            // 
            gbContato.Controls.Add(txtEmail);
            gbContato.Controls.Add(lblEmail);
            gbContato.Controls.Add(txTelefone);
            gbContato.Controls.Add(lblTelefone);
            gbContato.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gbContato.ForeColor = SystemColors.HotTrack;
            gbContato.Location = new Point(23, 229);
            gbContato.Name = "gbContato";
            gbContato.Size = new Size(364, 100);
            gbContato.TabIndex = 2;
            gbContato.TabStop = false;
            gbContato.Text = "Contato";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(77, 59);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(268, 27);
            txtEmail.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9.75F);
            lblEmail.ForeColor = SystemColors.Desktop;
            lblEmail.Location = new Point(11, 63);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(42, 17);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";
            // 
            // txTelefone
            // 
            txTelefone.Location = new Point(77, 26);
            txTelefone.Name = "txTelefone";
            txTelefone.Size = new Size(268, 27);
            txTelefone.TabIndex = 2;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Font = new Font("Segoe UI", 9.75F);
            lblTelefone.ForeColor = SystemColors.Desktop;
            lblTelefone.Location = new Point(11, 30);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(60, 17);
            lblTelefone.TabIndex = 3;
            lblTelefone.Text = "Telefone:";
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = Properties.Resources.bannerCadastrarCliente;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 75);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // gpMovimentacao
            // 
            gpMovimentacao.Controls.Add(dtDtCadastro);
            gpMovimentacao.Controls.Add(label1);
            gpMovimentacao.Controls.Add(lblDtCadastro);
            gpMovimentacao.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gpMovimentacao.ForeColor = SystemColors.HotTrack;
            gpMovimentacao.Location = new Point(415, 229);
            gpMovimentacao.Name = "gpMovimentacao";
            gpMovimentacao.Size = new Size(364, 100);
            gpMovimentacao.TabIndex = 2;
            gpMovimentacao.TabStop = false;
            gpMovimentacao.Text = "Movimentação";
            // 
            // dtDtCadastro
            // 
            dtDtCadastro.CustomFormat = "dd/MM/yyyy HH:mm";
            dtDtCadastro.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtDtCadastro.Format = DateTimePickerFormat.Custom;
            dtDtCadastro.Location = new Point(106, 26);
            dtDtCadastro.Name = "dtDtCadastro";
            dtDtCadastro.Size = new Size(200, 25);
            dtDtCadastro.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(11, 63);
            label1.Name = "label1";
            label1.Size = new Size(0, 17);
            label1.TabIndex = 4;
            // 
            // lblDtCadastro
            // 
            lblDtCadastro.AutoSize = true;
            lblDtCadastro.Font = new Font("Segoe UI", 9.75F);
            lblDtCadastro.ForeColor = SystemColors.Desktop;
            lblDtCadastro.Location = new Point(11, 30);
            lblDtCadastro.Name = "lblDtCadastro";
            lblDtCadastro.Size = new Size(80, 17);
            lblDtCadastro.TabIndex = 3;
            lblDtCadastro.Text = "Dt.Cadastro:";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnRegistrarEntrada);
            panel1.Controls.Add(btnCancelar);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 400);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 50);
            panel1.TabIndex = 8;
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
            // FrmRegistrarCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Controls.Add(gpMovimentacao);
            Controls.Add(gbContato);
            Controls.Add(gbDadosPessoais);
            Name = "FrmRegistrarCliente";
            Text = "Form2";
            gbDadosPessoais.ResumeLayout(false);
            gbDadosPessoais.PerformLayout();
            gbContato.ResumeLayout(false);
            gbContato.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gpMovimentacao.ResumeLayout(false);
            gpMovimentacao.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox gbDadosPessoais;
        private Label lblCPF;
        private Label lblNome;
        private GroupBox gbContato;
        private Label lblEmail;
        private Label lblTelefone;
        private PictureBox pictureBox1;
        private TextBox txtCPF;
        private TextBox txtNome;
        private TextBox txtEmail;
        private TextBox txTelefone;
        private GroupBox gpMovimentacao;
        private Label label1;
        private Label lblDtCadastro;
        private DateTimePicker dtDtCadastro;
        private Panel panel1;
        private Button btnRegistrarEntrada;
        private Button btnCancelar;
    }
}