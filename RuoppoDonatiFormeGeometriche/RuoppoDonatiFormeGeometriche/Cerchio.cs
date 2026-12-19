using System;

namespace RuoppoDonatiFormeGeometriche
{
    public class Cerchio : FiguraGeometrica
    {
        private double raggio;

        public Cerchio(double raggio)
        {
            this.raggio = raggio;
        }

        public double CalcolaArea()
        {
            return Math.PI * raggio * raggio;
        }

        public double CalcolaPerimetro()
        {
            return 2 * Math.PI * raggio;
        }
    }
}