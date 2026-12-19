namespace RuoppoDonatiFormeGeometriche
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcola_Click(object sender, EventArgs e)
        {
            
                // Prendo la misura scritta dall'utente e la trasformo in numero
                double misura = Convert.ToDouble(txtMisura.Text);

                // Controllo quale figura è stata scelta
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

                // Mostro i risultati
                lblArea.Text = "Area: " + figura.CalcolaArea();
                lblPerimetro.Text = "Perimetro: " + figura.CalcolaPerimetro();
            }
        }
    }

