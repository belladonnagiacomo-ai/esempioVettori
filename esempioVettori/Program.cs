namespace esempioVettori
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = 6;
            int[] numeri;//dichiarazione vettore
            numeri = new int[N]; //creazione del vettore

            //input utente sul vettore(fase separata dal resto
            for (int i = 0; i < N; i++) {
                Console.WriteLine("dammi un numero");
                numeri[i] = Convert.ToInt32(Console.ReadLine());
            }
            for(int i = 0;i < N; i++)
            {
                Console.Write("[" + numeri[i] + "] ");
            }
        }
    }
}
