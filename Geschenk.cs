using System;
using System.Collections.Generic;
using System.Text;

namespace OpdrachtMauiKerstLijstje
{
    public class Geschenk
    {
        public string Titel { get; set; }    
        public decimal? Prijs { get; set; }
        public string? Omschrijving { get; set; }
        public string? AfbeeldingURL { get; set; }
        public Persoon? Ontvanger { get; set; }
    }
}
