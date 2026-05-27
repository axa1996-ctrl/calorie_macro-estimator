namespace CalorieEstimator;

public partial class ResultsPage : ContentPage
{

	private readonly MakroTulos _tulos; 
	public ResultsPage(MakroTulos tulos)
	{
		InitializeComponent();
		_tulos = tulos;

		NaytaTiedot();
	}

	private void NaytaTiedot()
	{
		kaloriLabel.Text = $"{_tulos.Kalorit:F0} kcal";
		proteiiniLabel.Text = $"{_tulos.ProteiiniG:F1}g proteiinia";
		hiilariLabel.Text = $"{_tulos.HiilariG:F1}g hiilihydraattia";
        rasvaLabel.Text = $"{_tulos.RasvaG:F1}g rasvaa";

    }







}