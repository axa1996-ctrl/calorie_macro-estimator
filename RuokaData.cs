using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorieEstimator;

public static class RuokaData
{
    public static List<RuokaAine> Proteiinit = new List<RuokaAine>
    {
        new RuokaAine("Kananmuna", 137, 12.5, 0.5, 9.7),
        new RuokaAine("Raejuusto", 97, 11.0, 1.6, 4.3),
        new RuokaAine("Broilerin leikkele", 115, 20.0, 1.0, 3.0),
        new RuokaAine("Maustettu rahka", 85, 9.0, 6.0, 2.5),
    };

    public static List<RuokaAine> Hiilarit = new List<RuokaAine>
    {
        new RuokaAine("Kaurapuuro (kuiva)", 366, 12.0, 60.0, 7.0),
        new RuokaAine("Makaronit (kuiva)", 360, 13.0, 70.0, 1.5),
        new RuokaAine("Riisi (kuiva)", 365, 7.0, 78.0, 0.5),
        new RuokaAine("Ruisleipä", 230, 7.0, 40.0, 2.0),
    };

    public static List<RuokaAine> Rasvat = new List<RuokaAine>
    {
        new RuokaAine("Oliiviöljy", 900, 0.0, 0.0, 100.0),
        new RuokaAine("Pähkinät (cashew)", 570, 15.0, 20.0, 46.0),
        new RuokaAine("Avokado", 160, 2.0, 9.0, 15.0),
        new RuokaAine("Chiansiemenet", 490, 17.0, 4.0, 31.0),
    };
}

