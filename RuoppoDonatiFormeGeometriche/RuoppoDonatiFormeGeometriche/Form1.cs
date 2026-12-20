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
            else 
            {
                MessageBox.Show("Seleziona una figura geometrica valida.");
                return;
            }

            // Calcolo area e perimetro con la figura scelta e aggiorno le label
            lblArea.Text = "Area: " + figura.CalcolaArea();
            lblPerimetro.Text = "Perimetro: " + figura.CalcolaPerimetro();
        }

        
    }
}

