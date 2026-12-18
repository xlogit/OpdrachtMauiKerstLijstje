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
                Ontvanger = new Persoon
                {
                    Voornaam = "Emma",
                    Achternaam = "Hollins",
                    Geboortedatum = new DateTime(2003, 5, 10)
                }     
            });
        }

        public ObservableCollection<Geschenk> Geschenken { get; set; }
    }
}
