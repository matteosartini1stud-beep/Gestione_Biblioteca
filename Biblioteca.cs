using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestione_Biblioteca
{
    internal class Biblioteca
    {

        // Proprietà
        public string Titolo { get; set; }
        public string Indirizzo { get; set; }
        public double OraDiApertura { get; set; }
        public double OraDiChiusura { get; set; }
        public List<Libro> Libri { get; set; }

        // Costruttore 
        public Biblioteca( string titolo, string indirizzo, double oraDiApertura, double oraDiChiusura)
        {
            Titolo = titolo;
            Indirizzo = indirizzo;
            OraDiApertura = oraDiApertura;
            OraDiChiusura = oraDiChiusura;
            Libri = new List<Libro>();
        }
        public void AggiungiLibro(Libro libro)
        {
            Libri.Add(libro);
        }

        public string LibroPerTitolo(string titolo) 
        { 
            
        
        }

        public string LibroPerAutore(string autore)
        {

        }

        public int NumeroLibri()
        {
            return Libri.Count;
        }
        







        }
}
