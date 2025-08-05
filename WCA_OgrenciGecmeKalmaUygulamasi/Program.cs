using System.Collections;

namespace WCA_OgrenciGecmeKalmaUygulamasi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //öğrencinin 3 ders notunu alıp bu notlar ile genel ortalama bulup bu genel ortalama 60 ve üstü ise geçti değilse kaldı olarak ekrana bilgi veren uygulamayı yazınız
            Uygulama();


           


        }
        static void Uygulama()
        {
            double[] notlar;
            notlar=NotAl();
            DurumKontrol(OrtalamaBul(notlar));
            
        }



        static double[] NotAl()
        {
            double[] notlar = new double[0];
            while (true)
            {
                try
                {
                    Console.WriteLine("Not Giriniz ");
                    double not = Convert.ToDouble(Console.ReadLine());
                    DogruAralikmi(not);
                    Array.Resize(ref notlar, notlar.Length + 1);
                    notlar[notlar.Length - 1] = not;
                }
                catch (Exception)
                {
                    Console.WriteLine("Hatalı not girdiniz!!!");
                    continue;
                }
                Console.WriteLine("Tekrar Not Girmek İstiyormusunuz");
                if (Console.ReadKey().Key!=ConsoleKey.E)
                {
                    break;
                }
            }

            void DogruAralikmi(double sayi)
            {
                if (sayi < 0 || sayi > 100)
                {
                    throw new Exception("Hata");
                }
            }
            return notlar;
        }
        static double OrtalamaBul(params double[] notlar)
        {
            return notlar.Average();
        }
        static void DurumKontrol(double not)
        {
            Console.WriteLine(not > 59 ? "Geçti" : "Kaldı");
        }
       

    }
}
