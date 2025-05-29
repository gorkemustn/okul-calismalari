using System;

namespace WinFormsApp3
{
    public class Soru
    {
        public string Metin { get; set; }
        public string[] Secenekler { get; set; }
        public char DogruCevap { get; set; }

        public Soru(string metin, string[] secenekler, char dogruCevap)
        {
            Metin = metin;
            Secenekler = secenekler;
            DogruCevap = dogruCevap;
        }
    }
}
