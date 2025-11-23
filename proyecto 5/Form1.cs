using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace proyecto_5
{
    public class MainForm : Form
    {
        private PictureBox pictureBox;
        private Button openButton;
        private Button zoomInButton;
        private Button zoomOutButton;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        public MainForm()
        {
            CreateForm();
        }

        private void CreateForm()
        {
            // Configurar formulario
            this.Text = "Picture Viewer";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Crear PictureBox
            pictureBox = new PictureBox();
            pictureBox.Location = new Point(50, 50);
            pictureBox.Size = new Size(600, 400);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.BackColor = Color.LightGray;

            // Crear botón Abrir
            openButton = new Button();
            openButton.Text = "Abrir Imagen";
            openButton.Location = new Point(50, 470);
            openButton.Size = new Size(100, 30);
            openButton.Click += OpenButton_Click;

            // Crear botón Zoom In
            zoomInButton = new Button();
            zoomInButton.Text = "Zoom +";
            zoomInButton.Location = new Point(160, 470);
            zoomInButton.Size = new Size(80, 30);
            zoomInButton.Click += ZoomInButton_Click;

            // Crear botón Zoom Out
            zoomOutButton = new Button();
            zoomOutButton.Text = "Zoom -";
            zoomOutButton.Location = new Point(250, 470);
            zoomOutButton.Size = new Size(80, 30);
            zoomOutButton.Click += ZoomOutButton_Click;

            // Agregar controles al formulario
            this.Controls.Add(pictureBox);
            this.Controls.Add(openButton);
            this.Controls.Add(zoomInButton);
            this.Controls.Add(zoomOutButton);
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Seleccionar imagen";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        pictureBox.Image = Image.FromFile(openFileDialog.FileName);
                        this.Text = "Picture Viewer - " + Path.GetFileName(openFileDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al cargar la imagen: " + ex.Message, "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ZoomInButton_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image != null)
            {
                pictureBox.Width = (int)(pictureBox.Width * 1.1);
                pictureBox.Height = (int)(pictureBox.Height * 1.1);
            }
        }

        private void ZoomOutButton_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image != null)
            {
                pictureBox.Width = (int)(pictureBox.Width / 1.1);
                pictureBox.Height = (int)(pictureBox.Height / 1.1);
            }
        }
    }
}