using System;
using System.Windows.Forms;
namespace doitgriptho
{

    struct Producto
    {
        public string Codigo;
        public string Nombre;
        public double Precio;
        public int Cantidad;
    }
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCódigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtCantidad.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtPrecio.Text, out double precio))
            {
                MessageBox.Show("Ingrese un precio válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad))
            {
                MessageBox.Show("Ingrese una cantidad válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCantidad.Focus();
                return;
            }

            Producto prod;
            prod.Codigo = txtCódigo.Text;
            prod.Nombre = txtNombre.Text;
            prod.Precio = double.Parse(txtPrecio.Text);
            prod.Cantidad = int.Parse(txtCantidad.Text);

            double total = prod.Precio * prod.Cantidad;

            lblResultado.Text = $"Código: {prod.Codigo}\n" +
                                $"Nombre: {prod.Nombre}\n" +
                                $"Precio unitario: {prod.Precio:C}\n" +
                                $"Cantidad: {prod.Cantidad}\n" +
                                $"Total a pagar: {total:C}";

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCódigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            lblResultado.Text = "";
            txtCódigo.Focus();
        }
    }
}
