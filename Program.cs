namespace Gestione_Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("BENVENUTO NELLA MIA BIBLIOTECA!!");
            Console.WriteLine("Scegli un'opzione tra le seguenti:");
            Console.WriteLine("1. Agggiungi libro \n 2.Cerca libro in base al titolo \n 3. Cerca libro in base all'autore \n 4. Visualizza il numero dei libri. \n 5. Esci " );


            int scelta;
            scelta =int.Parse(Console.ReadLine());
            switch (scelta) 
            { 
                case 1:
                    Biblioteca.AggiungiLibro();
                    break;
                case 2:
                    




            }while (scelta != 5) ;
        }
    }
}
