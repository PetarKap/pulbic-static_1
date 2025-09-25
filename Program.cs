namespace pulbic_static_1
{
    internal class Program
    {
        public static class Glavno
        {
            public static void Unos(List<Banka>lstBanka)
            {
                Console.WriteLine("Unesite broj banaka : ");
                int br = int.Parse(Console.ReadLine());  
                for (int i=0; i<br; i++)
                {
                    Banka k = new Banka();
                    lstBanka.Add(k);
                }
            }
            public static void Ispis(List<Banka>lstBanka)
            {
               
                foreach(Banka k in lstBanka)
                {
                    Console.WriteLine("{0}",k.PodatciBanke);
                }
            }
            public static void Najvise(List<Banka> lstBanka)
            {
                Banka z = lstBanka[0];
                foreach(Banka k in lstBanka)
                {
                    if (k.Nagrada() > z.Nagrada()
                    {
                        z = k;
                    }
                }
                Console.WriteLine("Banka koja je izdvojila najviše novca je : {0} ", z.Naziv);
            }


        }
        static void Main()
        {
           List<Banka>lstBanka= new List<Banka>();
            Glavno.Unos(lstBanka);
            Glavno.Ispis(lstBanka);
            Glavno.Najvise(lstBanka);   
            //mate
            Console.ReadKey();

        }
    }
}
