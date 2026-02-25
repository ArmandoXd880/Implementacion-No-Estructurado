using System;
using System.IO;
using System.Windows.Forms;

namespace Implementacion_No_Estructurado
{
    public partial class Form1 : Form
    {
        string rutaArchivoActual = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrirArchivo = new OpenFileDialog();
            abrirArchivo.Filter = "Archivos de texto (*.log;*.srt)|*.log;*.srt|Todos los archivos (*.*)|*.*";

            if (abrirArchivo.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = abrirArchivo.FileName;

                try
                {
                    string contenidoCompleto = File.ReadAllText(rutaArchivoActual);
                    rtbContenido.Text = contenidoCompleto;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo: " + ex.Message);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "")
            {
                MessageBox.Show("Primero abre un archivo para modificarlo.");
                return;
            }

            try
            {
                string nuevoContenido = rtbContenido.Text;
                File.WriteAllText(rutaArchivoActual, nuevoContenido);

                MessageBox.Show("Archivo guardado con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hubo un error al guardar: " + ex.Message);
            }
        }
        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "") return;

            SaveFileDialog guardarCopia = new SaveFileDialog();
            string extension = Path.GetExtension(rutaArchivoActual).ToLower();
            if (extension == ".srt")
            {
                guardarCopia.Filter = "Archivo SRT (*.srt)|*.srt";
            }
            else
            {
                guardarCopia.Filter = "Archivo LOG (*.log)|*.log";
            }

            guardarCopia.Title = "¿Dónde quieres guardar la copia?";

            if (guardarCopia.ShowDialog() == DialogResult.OK)
            {
                File.Copy(rutaArchivoActual, guardarCopia.FileName, true);
                MessageBox.Show("Copia creada.");
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "") return;

            SaveFileDialog moverArchivo = new SaveFileDialog();
            string extension = Path.GetExtension(rutaArchivoActual).ToLower();
            if (extension == ".srt")
            {
                moverArchivo.Filter = "Archivo SRT (*.srt)|*.srt";
            }
            else
            {
                moverArchivo.Filter = "Archivo LOG (*.log)|*.log";
            }

            moverArchivo.Title = "¿A dónde quieres mover el archivo?";

            if (moverArchivo.ShowDialog() == DialogResult.OK)
            {
                File.Move(rutaArchivoActual, moverArchivo.FileName);
                rutaArchivoActual = moverArchivo.FileName;
                MessageBox.Show("Archivo movido de lugar.");
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual != "")
            {
                DialogResult respuesta = MessageBox.Show("¿Estás seguro de que quieres borrar el archivo Fisico?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (respuesta == DialogResult.Yes)
                {
                    File.Delete(rutaArchivoActual);
                    rtbContenido.Clear();
                    rutaArchivoActual = "";
                    MessageBox.Show("Archivo eliminado.");
                }
            }
        }
    }
}