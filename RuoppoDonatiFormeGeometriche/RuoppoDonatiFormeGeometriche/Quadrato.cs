using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class Quadrato : FiguraGeometrica
    {
        private double lato;
        
        // Crea il quadrato specificando la lunghezza del lato.
        public Quadrato(double lato)
        {
            this.lato = lato;
        }

        // Calcola l'area moltiplicando il lato per se stesso.
        public double CalcolaArea()
        {
            return lato * lato;
        }

        // Calcola il perimetro sommando i quattro lati uguali.
        public double CalcolaPerimetro()
        {
            return lato * 4;
        }
    }
}