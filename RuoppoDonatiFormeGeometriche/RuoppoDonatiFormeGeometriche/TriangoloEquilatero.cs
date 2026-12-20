using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class TriangoloEquilatero : FiguraGeometrica
    {
        private double lato;

        public TriangoloEquilatero(double lato)
        {
            this.lato = lato;
        }

        public double CalcolaArea()
        {
            return (Math.Sqrt(3) / 4) * lato * lato;
        }

        public double CalcolaPerimetro()
        {
            return lato * 3;
        }
    }
}