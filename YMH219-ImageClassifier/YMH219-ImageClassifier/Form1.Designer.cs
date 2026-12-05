namespace YMH219_ImageClassifier
{
    partial class Form1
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
            pbGorsel = new PictureBox();
            btnGorselSec = new Button();
            btnTahminEt = new Button();
            lblSonuc = new Label();
            lblGuven = new Label();
            ((System.ComponentModel.ISupportInitialize)pbGorsel).BeginInit();
            SuspendLayout();
            // 
            // pbGorsel
            // 
            pbGorsel.Location = new Point(12, 12);
            pbGorsel.Name = "pbGorsel";
            pbGorsel.Size = new Size(768, 344);
            pbGorsel.SizeMode = PictureBoxSizeMode.Zoom;
            pbGorsel.TabIndex = 0;
            pbGorsel.TabStop = false;
            // 
            // btnGorselSec
            // 
            btnGorselSec.Location = new Point(23, 405);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(89, 23);
            btnGorselSec.TabIndex = 1;
            btnGorselSec.Text = "Görüntü Seç";
            btnGorselSec.UseVisualStyleBackColor = true;
            btnGorselSec.Click += btnGorselSec_Click;
            // 
            // btnTahminEt
            // 
            btnTahminEt.Location = new Point(130, 405);
            btnTahminEt.Name = "btnTahminEt";
            btnTahminEt.Size = new Size(75, 23);
            btnTahminEt.TabIndex = 2;
            btnTahminEt.Text = "Tahmin Et";
            btnTahminEt.UseVisualStyleBackColor = true;
            btnTahminEt.Click += btnTahminEt_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(23, 372);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(59, 15);
            lblSonuc.TabIndex = 3;
            lblSonuc.Text = "Tahmin:...";
            // 
            // lblGuven
            // 
            lblGuven.AutoSize = true;
            lblGuven.Location = new Point(130, 372);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(53, 15);
            lblGuven.TabIndex = 4;
            lblGuven.Text = "Güven:...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblGuven);
            Controls.Add(lblSonuc);
            Controls.Add(btnTahminEt);
            Controls.Add(btnGorselSec);
            Controls.Add(pbGorsel);
            Name = "Form1";
            Text = "Image Classifier";
            ((System.ComponentModel.ISupportInitialize)pbGorsel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbGorsel;
        private Button btnGorselSec;
        private Button btnTahminEt;
        private Label lblSonuc;
        private Label lblGuven;
    }
}
