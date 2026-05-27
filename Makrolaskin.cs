using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui;

namespace CalorieEstimator;

public static class Makrolaskin
{
    public static MakroTulos LaskeMakrot(Henkilo h)
    {


        double bmr = 0;

        if (h.Sukupuoli == "Mies")
        {
            bmr = (10 * h.Paino) + (6.25 * h.Pituus) - (5 * h.Ika) + 5;
        }
        else
        {
             bmr = (10 * h.Paino) + (6.25 * h.Pituus) - (5 * h.Ika) - 161;

        }

        
        double tdee = 0;

        if (h.Aktiivisuustaso == "Kevyt")
        {
            tdee = bmr * 1.375;
        }
        else if(h.Aktiivisuustaso == "Kohtalainen")
        {
            tdee = bmr * 1.55;
        }
        else if(h.Aktiivisuustaso == "Raskas")
        {
            tdee = bmr * 1.725;
        }

        double cut = tdee - 500;
        double bulk = tdee + 300;

        double valitutKalorit;
        double proteiinGi;
        double hiilariG;
        double rasvatG;


        if (h.Tavoite == "Laihtuminen")
        {
            valitutKalorit = cut;
            proteiinGi = h.Paino * 2.5;
            rasvatG = h.Paino * 0.8;
        }
        else if (h.Tavoite == "Ylläpito")
        {
            valitutKalorit = tdee;
            proteiinGi = h.Paino * 2.0;
            rasvatG = h.Paino * 1.0;
        }
        else if (h.Tavoite == "Massakausi")
        {
            valitutKalorit = bulk;
            proteiinGi = h.Paino * 2.2;
            rasvatG = h.Paino * 1.1;
        }
        else
        {
            throw new Exception("Tuntematon tavoite");
        }

        double proteiiniKcal = proteiinGi * 4;
        double rasvaKcal = rasvatG * 9;
        double hiilaritKcal = valitutKalorit - proteiiniKcal - rasvaKcal;
        hiilariG = hiilaritKcal / 4;

        return new MakroTulos(valitutKalorit, proteiinGi, hiilariG, rasvatG);

    }
}
