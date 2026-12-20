using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class EsagonoRegolare : FiguraGeometrica
    {
        private double lato;

        // Crea l'esagono specificando la lunghezza del lato.
        public EsagonoRegolare(double lato)
        {
            this.lato = lato;
        }

        // Calcola l'area usando la formula dell'esagono regolare.
        public double CalcolaArea()
        {
            return (3 * Math.Sqrt(3) / 2) * lato * lato;
        }

        // Calcola il perimetro sommando i sei lati uguali.
        public double CalcolaPerimetro()
        {
            return lato * 6;
        }
    }
}