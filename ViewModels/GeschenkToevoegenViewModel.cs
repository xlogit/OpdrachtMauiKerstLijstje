using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace OpdrachtMauiKerstLijstje.ViewModels
{
    public class GeschenkToevoegenViewModel : INotifyPropertyChanged
    {
        private string _titel;

        public string Titel
        {
            get { return _titel; }
            set { _titel = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Titel")); }
        }

        private decimal? _prijs;

        public decimal? Prijs 
        { 
            get { return _prijs; }
            set { _prijs = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Prijs")); }
        }

        private string? _omschrijving;

        public string? Omschrijving 
        { 
            get { return _omschrijving; }
            set { _omschrijving = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Omschrijving")); }
        }

        private string? _afbeeldingurl;

        public string? AfbeeldingURL 
        { 
            get { return _afbeeldingurl; }
            set { _afbeeldingurl = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("AfbeeldingURL")); }
        }

        private Persoon? _ontvanger;

        public Persoon? Ontvanger 
        { 
            get { return _ontvanger; }
            set { _ontvanger = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Ontvanger")); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        
    }
}
