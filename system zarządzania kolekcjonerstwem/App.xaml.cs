using System_zarządzania_kolekcjonerstwem.Views;

namespace System_zarządzania_kolekcjonerstwem
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MainPage()));
        }
    }
}