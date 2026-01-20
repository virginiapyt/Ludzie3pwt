using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Xps.Serialization;

namespace Ludzie3pwt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Osoba> Osoby { get; set; }
        public Osoba WybranaOsoba { get; set; }
        public MainWindow()
        {
            Osoby = new ObservableCollection<Osoba>();
            Osoby.Add(new Osoba("Ola","Nowak",new DateOnly(2025,12,25),1.6,false));
            Osoby.Add(new Osoba("Ala","Kowalska", new DateOnly(2025, 12, 25), 1.7,false));
            Osoby.Add(new Osoba("Ewa","Nowak", new DateOnly(2025, 12, 25), 1.25,true));
            InitializeComponent();
            DataContext = this;
        }

        private void dodaj_Click(object sender, RoutedEventArgs e)
        {
            Osoba osoba = new Osoba();
            OsobaWindow window = new OsobaWindow(osoba);
            var result = window.ShowDialog();
            if (result == true) 
            {
                //dodanie rekordu
                Osoby.Add(osoba);
            }
        }

        private void edytuj_Click(object sender, RoutedEventArgs e)
        {  //to nie kopiuje osoby, tylko nazywa inaczej
            //zmieniamy oryginał = złe dla usera
            //Osoba osoba = WybranaOsoba;
            if (WybranaOsoba == null)
            {
                MessageBox.Show("nie wybrano rekordu");
                return;
            }

            Osoba osoba = (Osoba)WybranaOsoba.Clone();
            OsobaWindow window = new OsobaWindow(osoba);
            var result = window.ShowDialog();
            if (result == true)
            {  //edytowany rekord przeskakuje na koniec
                //Osoby.Remove(WybranaOsoba);
                //Osoby.Add(osoba);
                int index = Osoby.IndexOf(WybranaOsoba);
                Osoby.RemoveAt(index);
                Osoby.Insert(index, osoba);

            }
        }

        private void usun_Click(object sender, RoutedEventArgs e)
        {
            if (WybranaOsoba == null)
            {
                MessageBox.Show("nie wybrano rekordu");
                return;
            }

            var result= MessageBox.Show($"Czy usunąć {WybranaOsoba.Imie}",
                "potwirdzenie",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if(result == MessageBoxResult.Yes)
            {
                Osoby.Remove(WybranaOsoba);
            }
        }
    }
}