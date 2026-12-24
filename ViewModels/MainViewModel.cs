using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using Microsoft.Extensions.Diagnostics.Metrics;

namespace OpdrachtMauiKerstLijstje.ViewModels
{
    public class MainViewModel
    {
        public MainViewModel()
        {
           Geschenken = new ObservableCollection<Geschenk>();
            Geschenken.Add(new Geschenk 
            {
                Titel = "Shirt",
                AfbeeldingURL = "kerstmisshirt.jpg",
                Prijs = 10,
                Ontvanger = new Persoon
                {
                    Voornaam = "Emma",
                    Achternaam = "Hollins",
                    Geboortedatum = new DateTime(2003, 5, 10)
                }     
            });

            Geschenken.Add(new Geschenk
            {
                Titel = "Schoen",
                AfbeeldingURL = "",
                Prijs = 15,
                Ontvanger = new Persoon
                {
                    Voornaam = "Jake",
                    Achternaam = "Hopkins",
                    Geboortedatum = new DateTime(2006, 10, 15)
                }
            });
        }

        public ObservableCollection<Geschenk> Geschenken { get; set; }
    }
}
