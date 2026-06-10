using System_zarządzania_kolekcjonerstwem.Models;

namespace System_zarządzania_kolekcjonerstwem.Views;

public partial class CollectionPage : ContentPage
{
    private Kolekcja kolekcja;
	public CollectionPage(Kolekcja wybranaKolekcja)
	{
		InitializeComponent();

		kolekcja = wybranaKolekcja;

		NazwaKolekcjiLabel.Text = kolekcja.Nazwa;
		ListaElementow.ItemsSource = kolekcja.Elementy;
    }

    private async void DodajElement_Clicked(object sender, EventArgs e)
    {
        string nazwa = await DisplayPromptAsync(
            "Nowy element",
            "Podaj nazwę elementu:",
            "Dodaj",
            "Anuluj");

        if (string.IsNullOrWhiteSpace(nazwa))
            return;

        kolekcja.Elementy.Add(new ElementKolekcji
        {
            Nazwa = nazwa
        });

        MainPage.ZapiszWszystko();
    }

    private async void EdytujElement_Clicked(object sender, EventArgs e)
    {
        Button przycisk = sender as Button;
        ElementKolekcji element = przycisk.BindingContext as ElementKolekcji;

        string nowaNazwa = await DisplayPromptAsync(
            "Edycja elementu",
            "Podaj nową nazwę:",
            "Zapisz",
            "Anuluj",
            initialValue: element.Nazwa);

        if (string.IsNullOrWhiteSpace(nowaNazwa))
            return;

        element.Nazwa = nowaNazwa;

        MainPage.ZapiszWszystko();

        ListaElementow.ItemsSource = null;
        ListaElementow.ItemsSource = kolekcja.Elementy;
    }

    private async void UsunElement_Clicked(object sender, EventArgs e)
    {
        Button przycisk = sender as Button;
        ElementKolekcji element = przycisk.BindingContext as ElementKolekcji;

        bool decyzja = await DisplayAlert(
            "Usuwanie",
            $"Czy usunąć element: {element.Nazwa}?",
            "Tak",
            "Nie");

        if (!decyzja)
            return;

        kolekcja.Elementy.Remove(element);

        MainPage.ZapiszWszystko();
    }
}