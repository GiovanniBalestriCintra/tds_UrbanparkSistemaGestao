namespace frmUrbanPark.Parts
{
    partial class CtrCardMenu
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            lblTitulo2 = new Label();
            lblDescricao2 = new Label();
            pictureBox1 = new PictureBox();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(lblDescricao2);
            panel2.Controls.Add(lblTitulo2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(180, 150);
            panel2.TabIndex = 0;
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Location = new Point(67, 87);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(38, 15);
            lblTitulo2.TabIndex = 0;
            lblTitulo2.Text = "Titulo";
            // 
            // lblDescricao2
            // 
            lblDescricao2.AutoSize = true;
            lblDescricao2.Location = new Point(57, 111);
            lblDescricao2.Name = "lblDescricao2";
            lblDescricao2.Size = new Size(58, 15);
            lblDescricao2.TabIndex = 0;
            lblDescricao2.Text = "Descricao";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icoAddCar;
            pictureBox1.Location = new Point(49, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(70, 50);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // CtrCardMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Name = "CtrCardMenu";
            Size = new Size(180, 150);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblDescricao;
        private Label lblTitulo;
        private PictureBox picIcone;
        private Panel panel2;
        private Label lblTitulo2;
        private PictureBox pictureBox1;
        private Label lblDescricao2;
    }
}
