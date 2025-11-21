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

        public List<Libro> CercaTitolo(string titolo)
        {
            List<Libro> LibroTrovatoTitolo = new List<Libro>();
            foreach (Libro l in Libri)
            {
                if (l.Titolo.Contains(titolo))
                {
                    LibroTrovatoTitolo.Add(l);  // Così aggiungo il libro trovato in base al titolo all'interno della lista che salva tutti i libri con quel titolo
                }
                if (LibroTrovatoTitolo.Count() == 0)
                {
                    Console.WriteLine("Nessun libro trovato");
                    return LibroTrovatoTitolo;
                }
            }
        }


        public List <Libro> LibroPerAutore(string autore)
        {
            foreach (Libro l in Libri)
            {
                if (l.Autore.Contains(autore))
                {
                    List<Libro> LibroTrovatoAutore = new List<Libro>();
                    LibroTrovatoAutore.Add(l);  // Così aggiungo il libro trovato in base all'autore all'interno della lista che salva tutti i libri di quell'autore
                    return LibroTrovatoAutore;
                }
            }
        }

        public int NumeroLibri()
        {
            return Libri.Count;
        }
        







        }
}
