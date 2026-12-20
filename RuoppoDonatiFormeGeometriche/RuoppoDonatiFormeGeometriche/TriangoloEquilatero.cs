using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class TriangoloEquilatero : FiguraGeometrica
    {
        private double lato;

        // Crea il triangolo specificando la lunghezza del lato.
        public TriangoloEquilatero(double lato)
        {
            this.lato = lato;
        }

        // Calcola l'area usando la formula del triangolo equilatero.
        public double CalcolaArea()
        {
            return (Math.Sqrt(3) / 4) * lato * lato;
        }

        // Calcola il perimetro sommando i tre lati uguali.
        public double CalcolaPerimetro()
        {
            return lato * 3;
        }
    }
}