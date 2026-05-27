using System.Collections.ObjectModel;

namespace CalorieEstimator;

public partial class Annoslogiikka : ContentPage
{
	private ObservableCollection<AnnosRivi> rivit = new();
	public Annoslogiikka()
	{
		InitializeComponent();

        annosLista.ItemsSource = rivit;

		proteiiniPicker.ItemsSource = RuokaData.Proteiinit;
		proteiiniPicker.ItemDisplayBinding = new Binding("Nimi");

		hhPicker.ItemsSource = RuokaData.Hiilarit;
		hhPicker.ItemDisplayBinding = new Binding("Nimi");

		rasvaPicker.ItemsSource = RuokaData.Rasvat;
		rasvaPicker.ItemDisplayBinding = new Binding("Nimi");



	}



	private void PaivitaYhteenveto()
	{
		double pro = rivit.Sum(r => r.Pro);
		double hh = rivit.Sum(r => r.HH);
		double rasva = rivit.Sum(r => r.Rasva);
		double kcal = rivit.Sum(r => r.Kcal);

		double.TryParse(proTavoiteEntry.Text, out double proTavoite);
		double.TryParse(hhTavoiteEntry.Text, out double hhTavoite);
		double.TryParse(rasvaTavoiteEntry.Text, out double rasvaTavoite);

		double proJaljella = proTavoite - pro;
		double hhJaljella = hhTavoite - hh;
		double rasvaJaljella = rasvaTavoite - rasva;

		yhteenvetoLabel.Text =
			$"Yhteensä -> Pro: {pro:F1}g | HH: {hh:F1}g | Rasva: {rasva:F1} | Kalorit: {kcal:F1}" +
            $"Jäljellä -> Pro: {proJaljella:F1}g | HH: {hhJaljella:F1}g | Rasva: {rasvaJaljella:F1}g";
    }

    public class AnnosRivi
    {
        public RuokaAine Aine { get; set; }
        public double Grammat { get; set; }

        public double Pro => Aine.Proteiini * Grammat / 100;
        public double HH => Aine.Hiilihydraatti * Grammat / 100;
        public double Rasva => Aine.Rasva * Grammat / 100;
        public double Kcal => Aine.Kalorit * Grammat / 100;
    }

    public class Annos
    {
        public List<AnnosRivi> Rivit { get; set; } = new();

        public double YhteisPro => Rivit.Sum(r => r.Pro);
        public double YhteisHH => Rivit.Sum(r => r.HH);
        public double YhteisRasva => Rivit.Sum(r => r.Rasva);
        public double YhteisKcal => Rivit.Sum(r => r.Kcal);
    }

	private void LisaaProteiiniClicked(object sender, EventArgs e)
	{
		if (proteiiniPicker.SelectedItem is RuokaAine valittu && double.TryParse(grammaEntry.Text, out double grammamaarat))
		{
			rivit.Add(new AnnosRivi
			{
				Aine = valittu,
				Grammat = grammamaarat,
			});
			PaivitaYhteenveto();
			grammaEntry.Text = string.Empty;
		}
	}

    private void LisaaHiilariClicked(object sender, EventArgs e)
    {
        if (hhPicker.SelectedItem is RuokaAine valittu && double.TryParse(grammaEntry.Text, out double grammamaarat))
        {
            rivit.Add(new AnnosRivi
            {
                Aine = valittu,
                Grammat = grammamaarat,
            });
            PaivitaYhteenveto();
            grammaEntry.Text = string.Empty;
        }
    }

    private void LisaaRasvaClicked(object sender, EventArgs e)
    {
        if (rasvaPicker.SelectedItem is RuokaAine valittu && double.TryParse(grammaEntry.Text, out double grammamaarat))
        {
            rivit.Add(new AnnosRivi
            {
                Aine = valittu,
                Grammat = grammamaarat,
            });
            PaivitaYhteenveto();
            grammaEntry.Text = string.Empty;
        }
    }
}