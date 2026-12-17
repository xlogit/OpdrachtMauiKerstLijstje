using System;
using System.Collections.Generic;
using System.Text;

namespace OpdrachtMauiKerstLijstje
{
    public class Persoon
    {
        public string Voornaam { get; set; }
        public string Achternaam { get; set; }
        public DateTime Geboortedatum { get; set; }
        public int Leeftijd
        {
            get
            {
                if (DateTime.Today.Month < Geboortedatum.Month || DateTime.Today.Month == Geboortedatum.Month && DateTime.Today.Day < Geboortedatum.Day)
                {
                    return DateTime.Today.Year - Geboortedatum.Year - 1;
                }
                else
                {
                    return DateTime.Today.Year - Geboortedatum.Year;
                }
            }
        }

        public bool IsGeldig()
        {
            if (string.IsNullOrWhiteSpace(Voornaam))
            {
                return false;
            }

            if (Geboortedatum > DateTime.Today)
            {
                return false;
            }

            if (Geboortedatum == default)
            {
                return false;
            }

            return true;
        }
    }
}
