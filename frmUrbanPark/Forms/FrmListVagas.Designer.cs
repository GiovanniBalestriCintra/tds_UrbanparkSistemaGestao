namespace frmUrbanPark
{
    partial class FrmListVagas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmListVagas));
            flwCardVagas = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // flwCardVagas
            // 
            flwCardVagas.Dock = DockStyle.Fill;
            flwCardVagas.Location = new Point(0, 0);
            flwCardVagas.Name = "flwCardVagas";
            flwCardVagas.Padding = new Padding(15);
            flwCardVagas.Size = new Size(800, 450);
            flwCardVagas.TabIndex = 0;
            // 
            // FrmListVagas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flwCardVagas);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmListVagas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " ";
            Load += FrmListVagas_Load;
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flwCardVagas;
    }
}