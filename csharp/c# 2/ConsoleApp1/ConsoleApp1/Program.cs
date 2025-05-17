using System.Runtime.InteropServices;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Console.WriteLine("İsim giriniz (Fatih, weysel, hasan, görkem)");
            string isim = Console.ReadLine();
            if (isim == "fatih")
            {
                Console.WriteLine("Merhaba fatih bey, hoşgeldiniz");
            }
            else if (isim == "hasan")
            {
                Console.WriteLine("hasan bey hoşleidiniz");
            }
            else if (isim == "görkem")
            {
                Console.WriteLine("görkem bey daşagınızı yalarım");

            }
            else if (isim == "weysel")
            {
                 Console.WriteLine("weyselin amk");
            }
            else
            {
                Console.WriteLine("hatalı isim girdin gözünü sikierm bidaha oku");
            }*/
            /*Console.WriteLine(" 1 den 100 e kadar sayma");


            for (int i = 0; i <= 100; i += 2)
            {
                Console.WriteLine(i);
            }*/

            /*int[] sayılar = { 1, 4, 6, 8, 9, 36, 98, 44, 82, 91 };

            for (int i = 0; i < sayılar.Length; i ++)
            {
                Console.WriteLine(sayılar[i]);
            }*/
            araba yeniaraba1 = new araba("gorkemin" ,"26aga026" );
            araba yeniaraba2 = new araba("veysomun", "31aga031");
            araba yeniaraba3 = new araba("hasanımın", "07aga007");
            araba yeniaraba4 = new araba("fatihmin", "6aga006");

            Console.WriteLine(yeniaraba1.arabaKiminustune + " - " + yeniaraba1.arabaPlakasıne);
            Console.WriteLine(yeniaraba2.arabaKiminustune + " - " + yeniaraba2.arabaPlakasıne);
            Console.WriteLine(yeniaraba3.arabaKiminustune + " - " + yeniaraba3.arabaPlakasıne);
            Console.WriteLine(yeniaraba4.arabaKiminustune + " - " + yeniaraba4.arabaPlakasıne);



        }
    }
    class araba
    {
        public string arabaKiminustune;
        public string arabaPlakasıne;

        public araba(string arabaPlakasıne, string arabaKiminustune)
        {
            this.arabaKiminustune = arabaKiminustune;
            this.arabaPlakasıne = arabaPlakasıne;
        }



    }
}
