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

            double misura = Convert.ToDouble(txtMisura.Text);

            // La misura di una figura deve essere maggiore di zero
            if (misura < 0)
            {
                MessageBox.Show("Inserisci una misura maggiore di zero.");
                return;
            }

            // Controllo quale figura geometrica è stata scelta dall'utente e creo l'oggetto corrispondente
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
            else if (scelta == "Triangolo Equilatero")
            {
                figura = new TriangoloEquilatero(misura);
            }
            else if (scelta == "Esagono Regolare")
            {
                figura = new EsagonoRegolare(misura);
            }

            // Calcolo area e perimetro con la figura scelta e aggiorno le label
            lblArea.Text = "Area: " + Math.Round(figura.CalcolaArea(), 2);// Arrotondo a 2 decimali
            lblPerimetro.Text = "Perimetro: " + figura.CalcolaPerimetro();
        }
    }
}

