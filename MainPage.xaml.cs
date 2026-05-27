using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace CalorieEstimator
{
    public partial class MainPage : ContentPage
    {


        private ObservableCollection<Henkilo> asiakkaat = new();

        public MainPage()
        {
            InitializeComponent();

            sukupuoliPicker.ItemsSource = new List<string> { "Mies", "Nainen" };
            aktiivisuusPicker.ItemsSource = new List<string> { "Kevyt", "Kohtalainen", "Raskas" };
            tavoitePicker.ItemsSource = new List<string> { "Laihtuminen", "Ylläpito", "Massakausi" };
            
        }

        private async void LaskeMakrot_Clicked(object sender, EventArgs e)
        {
            var kayttaja = new Henkilo(
                etunimiEntry.Text,
                sukunimiEntry.Text,
                int.Parse(ikaEntry.Text),
                sukupuoliPicker.SelectedItem.ToString(),
                double.Parse(pituusEntry.Text),
                double.Parse(painoEntry.Text),
                aktiivisuusPicker.SelectedItem.ToString(),
                tavoitePicker.SelectedItem.ToString()
                );

            var tulos = Makrolaskin.LaskeMakrot(kayttaja);
            await Navigation.PushAsync(new ResultsPage(tulos));
        }

        private async void Tallenna_Clicked(object sender, EventArgs e)
        {
            try
            {
                var kayttaja = new Henkilo(
                etunimiEntry.Text,
                sukunimiEntry.Text,
                int.Parse(ikaEntry.Text),
                sukupuoliPicker.SelectedItem.ToString(),
                double.Parse(pituusEntry.Text),
                double.Parse(painoEntry.Text),
                aktiivisuusPicker.SelectedItem.ToString(),
                tavoitePicker.SelectedItem.ToString()
                );

                string json = JsonSerializer.Serialize(kayttaja);
                string dataPolku = Path.Combine(FileSystem.AppDataDirectory, "asiakkaat.dat");

                DisplayAlert("Tallennettu", "Asiakas tallennettu onnistuneesti", "OK");

                asiakkaat.Add(kayttaja);

            }
            catch (Exception ex)
            {
                DisplayAlert("Virhe", "Tarkista, että syötteet ovat ok", "OK");
            }

        }

        private async void KaloriKoneClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Annoslogiikka());

        }


    }
}
