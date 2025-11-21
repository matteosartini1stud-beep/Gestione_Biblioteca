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
        public string Nome { get; set; }
        public string Indirizzo { get; set; }
        public double OraDiApertura { get; set; }
        public double OraDiChiusura { get; set; }
        public List<Libro> Libri { get; set; }

        // Costruttore 
        public Biblioteca( string nome, string indirizzo, double oraDiApertura, double oraDiChiusura)
        {
            Nome = nome;
            Indirizzo = indirizzo;
            OraDiApertura = oraDiApertura;
            OraDiChiusura = oraDiChiusura;
            Libri = new List<Libro>();
        }







    }
}
