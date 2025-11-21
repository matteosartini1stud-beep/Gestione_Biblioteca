namespace Gestione_Biblioteca
{
    internal class Program
    {
        static void Main(string[] args)
        {

        // Commento per verficare modifica remota 
            Console.WriteLine("BENVENUTO NELLA MIA BIBLIOTECA!!");
            Console.WriteLine("Scegli un'opzione tra le seguenti:");
            Libro l1 = new Libro("Harry Potter", "J.K. Rowling", 1990);
            Libro l2 = new Libro("Frankenstein", "Maru Shelly", 1970);
            Biblioteca b1 = new Biblioteca("Biblioteca Malatestiana", "Via Cesena 2", 8.30, 18.30);
            Console.WriteLine("1. Agggiungi libro \n 2.Cerca libro in base al titolo \n 3. Cerca libro in base all'autore \n 4. Visualizza il numero dei libri. \n 5. Esci " );


            int scelta;
            scelta =int.Parse(Console.ReadLine());
            switch (scelta) 
            {
                 
                    case 1:
                        b1.AggiungiLibro(l1);
                        b1.AggiungiLibro(l2);
                    break;
                case 2:
                    Console.WriteLine("Inserire titolo da cercare");
                    string titolo;
                    titolo = Console.ReadLine();
                    CercaTitolo(titolo);
                    break;
                case 3:
                    Console.WriteLine("Inserisci l'autore da cercare");
                    string autore;
                    autore = Console.ReadLine();
                    b1.CercaAutore(autore);
                    break;
                case 4:
                    b1.NumeroLibri();
                    break;
                case 5:
                    break;;
                } while (scelta != 5) ;
        }
    }
}
