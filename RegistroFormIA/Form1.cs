using System;
using System.IO;
using System.Windows.Forms;

namespace RegistroFormIA
{
    public partial class Form1 : Form
    {
        private readonly string rutaArchivo;

        public Form1()
        {
            InitializeComponent();

            // Guardar el archivo en la carpeta del programa
            rutaArchivo = Path.Combine(Application.StartupPath, "Registro.txt");
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string apellidos = txtApellido.Text.Trim();
            string edadTexto = txtEdad.Text.Trim();
            string estaturaTexto = txtEstatura.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellidos) ||
                string.IsNullOrWhiteSpace(edadTexto))
            {
                MessageBox.Show("Complete al menos Nombre, Apellidos y Edad.",
                                "Advertencia",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(edadTexto, out int edad))
            {
                MessageBox.Show("La edad debe ser un número válido.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            string genero = "No especificado";
            if (rbHombre.Checked) genero = "Hombre";
            else if (rbMujer.Checked) genero = "Mujer";

            string datos =
                $"Nombre: {nombre}{Environment.NewLine}" +
                $"Apellidos: {apellidos}{Environment.NewLine}" +
                $"Edad: {edad}{Environment.NewLine}" +
                $"Estatura: {estaturaTexto}{Environment.NewLine}" +
                $"Teléfono: {telefono}{Environment.NewLine}" +
                $"Género: {genero}{Environment.NewLine}";

            try
            {
                File.AppendAllText(rutaArchivo, datos + Environment.NewLine);

                MessageBox.Show("Datos guardados correctamente.\n\n" + datos,
                                "Información - Actividad 04",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el archivo:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
        }
    }
}

