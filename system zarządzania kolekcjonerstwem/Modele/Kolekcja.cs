using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System_zarządzania_kolekcjonerstwem.Models
{
    public class Kolekcja
    {
        public string Nazwa {  get; set; } = "";
        public ObservableCollection<ElementKolekcji> Elementy { get; set; } = new();

    }
}
