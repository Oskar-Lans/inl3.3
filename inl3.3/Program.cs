using System;

namespace inl33
{
    class Program
    {
        static void Main(string[] args)
        {
            int tKostnad = 80;
            string valuta = "kr";
            string timmarString = " ";
            int summa = 0;
            int timmar = 0;

            Console.WriteLine($"Välkommen till bil uthyrningen! Det kostar {tKostnad}{valuta} per timme att hyra bilen. Hur många hela timmar vill du hyra?");
            timmarString = Console.ReadLine();
            if(Int32.TryParse(timmarString, out timmar))
            {
                summa = timmar * tKostnad;
                if(summa > 950)
                {
                    summa = 950;
                }
                Console.WriteLine($"Det kommer att kosta {summa}{valuta} att hyra bilen i {timmar} timmar");
            }
        }
    }
}