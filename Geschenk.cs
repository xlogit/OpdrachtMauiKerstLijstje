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

        public bool IsGeldig()
        {
            if (string.IsNullOrWhiteSpace(Titel))
            {
                return false;
            }

            if (Prijs != null)
            {
                if (Prijs.Value < 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
