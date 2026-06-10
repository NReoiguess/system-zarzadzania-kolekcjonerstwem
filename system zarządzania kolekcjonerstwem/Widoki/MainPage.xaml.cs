using System.Diagnostics;
using System_zarządzania_kolekcjonerstwem.Models;
using System.Collections.ObjectModel;

namespace System_zarządzania_kolekcjonerstwem.Views;

public partial class MainPage : ContentPage
{
	public static ObservableCollection<Kolekcja> Kolekcje = new();

	private string sciezkaPliku = Path.Combine(FileSystem.AppDataDirectory, "kolekcje.txt");
    public MainPage()
	{
		InitializeComponent();

		Debug.WriteLine($"Ścieżka do pliku: {sciezkaPliku}");
		WczytajDane();

        ListaKolekcji.ItemsSource = Kolekcje;
    }
    private async void DodajKolekcje_Clicked(object sender, EventArgs e)
    {
        string nazwa = await DisplayPromptAsync(
            "Nowa kolekcja",
            "Podaj nazwę kolekcji:",
            "Dodaj",
            "Anuluj");

        if (string.IsNullOrWhiteSpace(nazwa))
            return;

        Kolekcje.Add(new Kolekcja
        {
            Nazwa = nazwa
        });

        ZapiszDane();
    }

    private async void ListaKolekcji_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Kolekcja kolekcja = e.CurrentSelection.FirstOrDefault() as Kolekcja;

        if (kolekcja == null)
            return;

        ListaKolekcji.SelectedItem = null;

        await Navigation.PushAsync(new CollectionPage(kolekcja));
    }

    private async void UsunKolekcje_Clicked(object sender, EventArgs e)
    {
        Button przycisk = sender as Button;
        Kolekcja kolekcja = przycisk.BindingContext as Kolekcja;

        bool decyzja = await DisplayAlert(
            "Usuwanie",
            $"Czy usunąć kolekcję: {kolekcja.Nazwa}?",
            "Tak",
            "Nie");

        if (!decyzja)
            return;

        Kolekcje.Remove(kolekcja);
        ZapiszDane();
    }

    public void ZapiszDane()
    {
        List<string> linie = new();

        foreach (Kolekcja kolekcja in Kolekcje)
        {
            linie.Add("KOLEKCJA|" + kolekcja.Nazwa);

            foreach (ElementKolekcji element in kolekcja.Elementy)
            {
                linie.Add("ELEMENT|" + element.Nazwa);
            }
        }

        File.WriteAllLines(sciezkaPliku, linie);
    }

    private void WczytajDane()
    {
        Kolekcje.Clear();

        if (!File.Exists(sciezkaPliku))
            return;

        string[] linie = File.ReadAllLines(sciezkaPliku);

        Kolekcja aktualnaKolekcja = null;

        foreach (string linia in linie)
        {
            if (linia.StartsWith("KOLEKCJA|"))
            {
                string nazwa = linia.Replace("KOLEKCJA|", "");

                aktualnaKolekcja = new Kolekcja
                {
                    Nazwa = nazwa
                };

                Kolekcje.Add(aktualnaKolekcja);
            }
            else if (linia.StartsWith("ELEMENT|") && aktualnaKolekcja != null)
            {
                string nazwa = linia.Replace("ELEMENT|", "");

                aktualnaKolekcja.Elementy.Add(new ElementKolekcji
                {
                    Nazwa = nazwa
                });
            }
        }
    }

    public static void ZapiszWszystko()
    {
        string sciezka = Path.Combine(FileSystem.AppDataDirectory, "kolekcje.txt");

        List<string> linie = new();

        foreach (Kolekcja kolekcja in Kolekcje)
        {
            linie.Add("KOLEKCJA|" + kolekcja.Nazwa);

            foreach (ElementKolekcji element in kolekcja.Elementy)
            {
                linie.Add("ELEMENT|" + element.Nazwa);
            }
        }

        File.WriteAllLines(sciezka, linie);
    }
}

