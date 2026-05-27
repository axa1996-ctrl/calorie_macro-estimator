using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorieEstimator;

public class RuokaAine
{
    public string Nimi { get; set; }
    public double Kalorit { get; set; }
    public double Proteiini { get; set; }
    public double Hiilihydraatti { get; set; }
    public double Rasva { get; set; }

    public RuokaAine(string nimi, double kalorit, double proteiini, double hiilihydraatti, double rasva)
    {
        Nimi = nimi;
        Kalorit = kalorit;
        Proteiini = proteiini;
        Hiilihydraatti = hiilihydraatti;
        Rasva = rasva;
    }

    // Palauttaa arvot annoskoon (grammoina) mukaan
    public RuokaAine LaskeAnnos(double grammaa)
    {
        return new RuokaAine(
            Nimi,
            Kalorit * grammaa / 100.0,
            Proteiini * grammaa / 100.0,
            Hiilihydraatti * grammaa / 100.0,
            Rasva * grammaa / 100.0
        );
    }
}