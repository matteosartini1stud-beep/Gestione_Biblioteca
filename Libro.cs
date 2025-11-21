using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestione_Biblioteca
{
    internal class Libro
    {
        // Proprietà del libro
        public string Titolo { get; set; }
        public string Autore { get; set; }
        public int NumPagine { get; set; }
        public int AnnoPubblicazione { get; set; }

        // Costruttore
        public Libro(string titolo, string autore, int numPagine, int annoPubblicazione)
        {
            Titolo = titolo;
            Autore = autore;
            NumPagine = numPagine;
            AnnoPubblicazione = annoPubblicazione;
        }
        // Metodo per visualizzare le informazioni del libro
        public override string ToString()
        {
            return $"{Titolo} di {Autore}, Numero delle pagine: {NumPagine}, Pubblicato nel {AnnoPubblicazione}";
        }
        public string ReadingTime()
        {
            string ore = "0h";
            if (NumPagine < 100)
                ore = "1h";
            if (NumPagine >= 100 && NumPagine <= 200)
                ore = "2h";
            else
                ore = ">2h";
            return ore;
        }

    }
}
