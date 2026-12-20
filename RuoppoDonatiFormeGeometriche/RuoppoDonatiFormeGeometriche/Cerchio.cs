using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class Cerchio : FiguraGeometrica
    {
        private double raggio;

        // Crea il cerchio specificando la lunghezza del raggio.
        public Cerchio(double raggio)
        {
            this.raggio = raggio;
        }

        // Calcola l'area usando il raggio.
        public double CalcolaArea()
        {
            return Math.PI * raggio * raggio;
        }

        // Calcola la circonferenza del cerchio.
        public double CalcolaPerimetro()
        {
            return 2 * Math.PI * raggio;
        }
    }
}