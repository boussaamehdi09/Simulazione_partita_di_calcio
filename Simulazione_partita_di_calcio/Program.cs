namespace Simulazione_partita_di_calcio
{
    internal class Program
    {
        static int RandomGol()
        {
            Random random = new Random();
            return random.Next(0,100 );
        }
        static int valoreSquadraA(int[]valSquadraA) 
        {
            Random rand= new Random();

            int sommaA = 0;
            for (int i = 0; i < valSquadraA.Length; i++) 
            {
                int pSA=rand.Next(40,100);
                sommaA = sommaA + valSquadraA[i];
            }
            return sommaA;
        }

        static int valoreSquadraB(int[] valSquadraB)
        {
            Random rand = new Random();

            int sommaB = 0;
            for (int i = 0; i < valSquadraB.Length; i++)
            {
                int pSB = rand.Next(40, 100);
                sommaB = sommaB + valSquadraB[i];
            }
            return sommaB;
        }
        
        static void Main(string[] args)
        {
            int[] vSquadraA = new int[10];
            int[] vSquadraB = new int[10];

            
            int risA = 0;
            int risB = 0;

            for (int i = 0; i < vSquadraA.Length; i++)
            {
                risA = risA + vSquadraA[i];

            }
            for (int i = 0; i < vSquadraB.Length; i++)
            {
                risB = risB + vSquadraB[i];

            }


            // minutaggio partita (0 - 90)
            int gol=0;
            for (int i = 0; i < 90; i++)
            {
                
                if (RandomGol() > 5)
                {
                    Console.WriteLine( "nessuno ha fatto gol");
                }
                if (RandomGol() < 5)
                {
                    Console.WriteLine(" c'è un gol da qualche squadra");// modifico e metto " al minuto ... la squadra A/B ha fatto gol
                    gol++;
                }
            }
            Console.WriteLine("gol fatti" + gol);
            
            
        }
    }
}
