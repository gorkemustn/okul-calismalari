namespace WinFormsApp3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblSoru;
        private RadioButton radioA;
        private RadioButton radioB;
        private RadioButton radioC;
        private RadioButton radioD;
        private Button btnCevapla;
        private Label lblSure;
        private Label lblSonuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSoru = new Label();
            radioA = new RadioButton();
            radioB = new RadioButton();
            radioC = new RadioButton();
            radioD = new RadioButton();
            btnCevapla = new Button();
            lblSure = new Label();
            lblSonuc = new Label();
            panelHosgeldiniz = new Panel();
            btnHosgeldiniz = new Button();
            lblHosgeldinizP = new Label();
            panelHosgeldiniz.SuspendLayout();
            SuspendLayout();
            // 
            // lblSoru
            // 
            lblSoru.Location = new Point(30, 20);
            lblSoru.Name = "lblSoru";
            lblSoru.Size = new Size(600, 60);
            lblSoru.TabIndex = 0;
            lblSoru.Text = "Soru Metni";
            lblSoru.Visible = false;
            // 
            // radioA
            // 
            radioA.Location = new Point(50, 100);
            radioA.Name = "radioA";
            radioA.Size = new Size(300, 30);
            radioA.TabIndex = 1;
            radioA.Visible = false;
            // 
            // radioB
            // 
            radioB.Location = new Point(50, 140);
            radioB.Name = "radioB";
            radioB.Size = new Size(300, 30);
            radioB.TabIndex = 2;
            radioB.Visible = false;
            // 
            // radioC
            // 
            radioC.Location = new Point(50, 180);
            radioC.Name = "radioC";
            radioC.Size = new Size(300, 30);
            radioC.TabIndex = 3;
            radioC.Visible = false;
            // 
            // radioD
            // 
            radioD.Location = new Point(50, 220);
            radioD.Name = "radioD";
            radioD.Size = new Size(300, 30);
            radioD.TabIndex = 4;
            radioD.Visible = false;
            // 
            // btnCevapla
            // 
            btnCevapla.Location = new Point(50, 270);
            btnCevapla.Name = "btnCevapla";
            btnCevapla.Size = new Size(100, 30);
            btnCevapla.TabIndex = 5;
            btnCevapla.Text = "Cevapla";
            btnCevapla.Visible = false;
            btnCevapla.Click += btnCevapla_Click;
            // 
            // lblSure
            // 
            lblSure.Location = new Point(50, 320);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(200, 30);
            lblSure.TabIndex = 7;
            lblSure.Text = "Süre: ";
            lblSure.Visible = false;
            // 
            // lblSonuc
            // 
            lblSonuc.Location = new Point(50, 360);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(400, 30);
            lblSonuc.TabIndex = 8;
            // 
            // panelHosgeldiniz
            // 
            panelHosgeldiniz.BackColor = SystemColors.ActiveCaption;
            panelHosgeldiniz.Controls.Add(btnHosgeldiniz);
            panelHosgeldiniz.Controls.Add(lblHosgeldinizP);
            panelHosgeldiniz.Font = new Font("Bahnschrift Condensed", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            panelHosgeldiniz.Location = new Point(156, 1);
            panelHosgeldiniz.Name = "panelHosgeldiniz";
            panelHosgeldiniz.Size = new Size(397, 451);
            panelHosgeldiniz.TabIndex = 10;
            
            // 
            // btnHosgeldiniz
            // 
            btnHosgeldiniz.BackColor = Color.Salmon;
            btnHosgeldiniz.Font = new Font("Bahnschrift Condensed", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnHosgeldiniz.Location = new Point(124, 242);
            btnHosgeldiniz.Name = "btnHosgeldiniz";
            btnHosgeldiniz.Size = new Size(149, 101);
            btnHosgeldiniz.TabIndex = 1;
            btnHosgeldiniz.Text = "Quize Başla ";
            btnHosgeldiniz.UseVisualStyleBackColor = false;
            btnHosgeldiniz.Click += btnHosgeldiniz_Click;
            // 
            // lblHosgeldinizP
            // 
            lblHosgeldinizP.AutoSize = true;
            lblHosgeldinizP.Font = new Font("Bahnschrift Condensed", 26.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 162);
            lblHosgeldinizP.Location = new Point(10, 83);
            lblHosgeldinizP.Name = "lblHosgeldinizP";
            lblHosgeldinizP.Size = new Size(389, 42);
            lblHosgeldinizP.TabIndex = 0;
            lblHosgeldinizP.Text = "Quiz Uygulamasına Hoşgeldiniz !";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 450);
            Controls.Add(panelHosgeldiniz);
            Controls.Add(lblSoru);
            Controls.Add(radioA);
            Controls.Add(radioB);
            Controls.Add(radioC);
            Controls.Add(radioD);
            Controls.Add(btnCevapla);
            Controls.Add(lblSure);
            Controls.Add(lblSonuc);
            Name = "Form1";
            Text = "Quiz Uygulaması";
            panelHosgeldiniz.ResumeLayout(false);
            panelHosgeldiniz.PerformLayout();
            ResumeLayout(false);
        }
        private Panel panelHosgeldiniz;
        private Label lblHosgeldinizP;
        private Button btnHosgeldiniz;
    }
}
