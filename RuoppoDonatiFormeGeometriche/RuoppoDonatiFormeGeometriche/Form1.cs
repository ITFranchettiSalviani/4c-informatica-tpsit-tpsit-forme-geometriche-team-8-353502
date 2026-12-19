namespace RuoppoDonatiFormeGeometriche
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void btnCalcola_Click(object sender, EventArgs e)
        {

            // Data la misura scritta dall'utente, la trasformo in numero
            double misura = Convert.ToDouble(txtMisura.Text);

            // Figura scelta
            string scelta = cmbFigura.Text;
            FiguraGeometrica figura = null;

            if (scelta == "Quadrato")
            {
                figura = new Quadrato(misura);
            }
            else if (scelta == "Cerchio")
            {
                figura = new Cerchio(misura);
            }

            // Risultati
            lblArea.Text = "Area: " + figura.CalcolaArea();
            lblPerimetro.Text = "Perimetro: " + figura.CalcolaPerimetro();
        }

        
    }
}

