using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FormularioCsharpIA
{
    public partial class Form1 : Form
    {
        private readonly string rutaArchivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "3OLIDTS2025.txt"
        );

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Aquí puedes inicializar valores si quieres
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            string nombre = tbNombre.Text.Trim();
            string apellidos = tbApellidos.Text.Trim();
            string tel = tbTelefono.Text.Trim();
            string edad = tbEdad.Text.Trim();
            string estatura = tbEstatura.Text.Trim();

            string genero = rbFemenino.Checked ? "Femenino" :
                            rbMasculino.Checked ? "Masculino" : "No especificado";

            // Usamos StringBuilder para más claridad
            var datos = new StringBuilder();
            datos.AppendLine($"Nombre   : {nombre}");
            datos.AppendLine($"Apellidos: {apellidos}");
            datos.AppendLine($"Teléfono : {tel}");
            datos.AppendLine($"Edad     : {edad}");
            datos.AppendLine($"Estatura : {estatura}");
            datos.AppendLine($"Género   : {genero}");

            try
            {
                // Guardar en archivo
                using (StreamWriter writer = new StreamWriter(rutaArchivo, true, Encoding.UTF8))
                {
                    writer.WriteLine(datos.ToString());
                    writer.WriteLine(new string('-', 40));
                }

                MessageBox.Show(
                    "Datos guardados con éxito:\n\n" + datos.ToString(),
                    "Confirmación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al guardar los datos:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void LimpiarCampos()
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
        }
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellidos.Text) ||
                string.IsNullOrWhiteSpace(tbTelefono.Text) ||
                string.IsNullOrWhiteSpace(tbEdad.Text) ||
                string.IsNullOrWhiteSpace(tbEstatura.Text))
            {
                MessageBox.Show(
                    "Por favor, complete todos los campos antes de guardar.",
                    "Campos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }
            return true;
        }
    }
}

