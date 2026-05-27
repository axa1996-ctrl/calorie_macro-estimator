using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalorieEstimator;

public record Henkilo(
    string Etunimi,
    string Sukunimi,
    int Ika,
    string Sukupuoli,
    double Pituus,
    double Paino,
    string Aktiivisuustaso,
    string Tavoite
    );


