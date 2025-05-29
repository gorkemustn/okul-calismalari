using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        private List<Soru> sorular = new List<Soru>();
        private int soruIndex = 0;
        private int dogruSayisi = 0;
        private System.Windows.Forms.Timer timer;
        private int kalanSure = 10;

        public Form1()
        {
            InitializeComponent();
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
        }

        private void btnHosgeldiniz_Click(object sender, EventArgs e)
        {
            panelHosgeldiniz.Visible = false;
            lblSoru.Visible = true;
            radioA.Visible = true;
            radioB.Visible = true;
            radioC.Visible = true;
            radioD.Visible = true;
            btnCevapla.Visible = true;
            lblSure.Visible = true;
            lblSonuc.Visible = true;

            try
            {
                sorular.Clear();
                soruIndex = 0;
                dogruSayisi = 0;

                string[] satirlar = File.ReadAllLines(@"C:\Users\gorke\OneDrive\Masaüstü\c#\forms final\WinFormsApp3\WinFormsApp3\sorular1.txt");
                foreach (string satir in satirlar)
                {
                    string[] parcalar = satir.Split('|');
                    if (parcalar.Length == 6)
                    {
                        string metin = parcalar[0];
                        string[] secenekler = new string[] { parcalar[1], parcalar[2], parcalar[3], parcalar[4] };
                        char dogru = char.Parse(parcalar[5].Trim());
                        sorular.Add(new Soru(metin, secenekler, dogru));
                    }
                }

                SoruGoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void SoruGoster()
        {
            if (soruIndex >= sorular.Count)
            {
                timer.Stop();
                MessageBox.Show($"Quiz Bitti! Doðru Sayýsý: {dogruSayisi}");

                panelHosgeldiniz.Visible = true;
                lblSoru.Visible = false;
                radioA.Visible = false;
                radioB.Visible = false;
                radioC.Visible = false;
                radioD.Visible = false;
                btnCevapla.Visible = false;
                lblSure.Visible = false;
                lblSonuc.Visible = false;

                lblSoru.Text = "Quiz Bitti!";
                return;
            }

            kalanSure = 10;
            lblSure.Text = "Süre: 10";
            timer.Start();

            Soru soru = sorular[soruIndex];
            lblSoru.Text = soru.Metin;
            radioA.Text = "A) " + soru.Secenekler[0];
            radioB.Text = "B) " + soru.Secenekler[1];
            radioC.Text = "C) " + soru.Secenekler[2];
            radioD.Text = "D) " + soru.Secenekler[3];

            radioA.Checked = false;
            radioB.Checked = false;
            radioC.Checked = false;
            radioD.Checked = false;

            lblSonuc.Text = "";
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (soruIndex >= sorular.Count)
            {
                timer.Stop();
                return;
            }
            kalanSure--;
            lblSure.Text = "Süre: " + kalanSure;

            if (kalanSure == 0)
            {
                timer.Stop();
                lblSonuc.Text = "Süre doldu! Doðru cevap: " + sorular[soruIndex].DogruCevap;
                soruIndex++;
                TimerBekleVeDevamEt();
            }
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (soruIndex >= sorular.Count)
                return;
            timer.Stop();

            char secim = ' ';
            if (radioA.Checked) secim = 'A';
            else if (radioB.Checked) secim = 'B';
            else if (radioC.Checked) secim = 'C';
            else if (radioD.Checked) secim = 'D';

            if (secim == sorular[soruIndex].DogruCevap)
            {
                dogruSayisi++;
                lblSonuc.Text = "Doðru!";
            }
            else
            {
                lblSonuc.Text = $"Yanlýþ! Doðru cevap: {sorular[soruIndex].DogruCevap}";
            }

            soruIndex++;
            TimerBekleVeDevamEt();
        }

        private async void TimerBekleVeDevamEt()
        {
            await Task.Delay(2000);
            SoruGoster();
        }
    }
}