using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Collections.ObjectModel;

namespace OpdrachtMauiKerstLijstje.ViewModels
{
    public class GeschenkToevoegenViewModel : INotifyPropertyChanged
    {
        private string _titel = string.Empty;

        public GeschenkToevoegenViewModel() 
        {
            Personen = new ObservableCollection<Persoon>();

            Personen.Add(new Persoon
            {
                Voornaam = "Emma",
                Achternaam = "Smith",
                Geboortedatum = new DateTime(2003, 5, 10)
            });
        }

        public string Titel
        {
            get { return _titel; }
            set
            {
                if (value != _titel)
                {
                    _titel = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Titel"));
                }
            }
        }

        private decimal? _prijs;

        public decimal? Prijs
        {
            get { return _prijs; }
            set
            {
                if (value != _prijs)
                {
                    _prijs = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Prijs"));
                }
            }
        }

        private string? _omschrijving;

        public string? Omschrijving
        {
            get { return _omschrijving; }
            set
            {
                if (value != _omschrijving)
                {
                    _omschrijving = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Omschrijving"));
                }
            }
        }

        private string? _afbeeldingurl;

        public string? AfbeeldingURL
        {
            get { return _afbeeldingurl; }
            set
            {
                if (value != _afbeeldingurl)
                {
                    _afbeeldingurl = value; 
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("AfbeeldingURL"));
                }
            }
        }

        private Persoon? _ontvanger;

        public Persoon? Ontvanger
        {
            get { return _ontvanger; }
            set
            {
                if (value != _ontvanger)
                {
                    _ontvanger = value; 
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Ontvanger"));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Persoon> Personen { get; set; }
    }
}
