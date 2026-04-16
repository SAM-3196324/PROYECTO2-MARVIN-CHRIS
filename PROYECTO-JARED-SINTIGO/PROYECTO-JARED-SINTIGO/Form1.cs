using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_JARED_SINTIGO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int _totalErrores = 0;
        private bool EsNombreValido(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre);
        }

        private void RegistrarActividad(string mensaje)
        {
            try
            {
                File.AppendAllText(@"log.txt", $"{DateTime.Now}: {mensaje}{Environment.NewLine}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al escribir log: {ex.Message}");
            }
        }

        private bool GuardarUsuario(string nombre)
        {
            if (!EsNombreValido(nombre))
            {
                _totalErrores++;
                RegistrarActividad($"ERROR: Nombre inválido. Total errores: {_totalErrores}");
                return false;
            }

            RegistrarActividad($"USUARIO GUARDADO: {nombre}");
            return true;
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {

            bool resultado = GuardarUsuario(txtNombre.Text);

            if (resultado)
            {
                MessageBox.Show("Usuario guardado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("El nombre no puede estar vacío.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            lblErrores.Text = $"Errores totales: {_totalErrores}";
        }

        private void btnTest_Click_1(object sender, EventArgs e)
        {

            GuardarUsuario("");
            GuardarUsuario(null);
            GuardarUsuario("Juan Pérez");
        }
    }
}
