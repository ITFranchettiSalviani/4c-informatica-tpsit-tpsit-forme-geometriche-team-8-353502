using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class Quadrato : FiguraGeometrica
    {
        private double lato;
        
        public Quadrato(double lato)
        {
            this.lato = lato;
        }

        public double CalcolaArea()
        {
            return lato * lato;
        }

        public double CalcolaPerimetro()
        {
            return lato * 4;
        }
    }
}