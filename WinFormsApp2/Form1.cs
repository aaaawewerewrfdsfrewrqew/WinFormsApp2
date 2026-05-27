using System;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            btnFrom.Click += btnFrom_Click;
            btnTo.Click += btnTo_Click;
            btnCopy.Click += btnCopy_Click;
        }

        private void btnFrom_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtFrom.Text = ofd.FileName;
            }
        }

        private void btnTo_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtTo.Text = fbd.SelectedPath;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            CopyFile();
        }

        private void CopyFile()
        {
            try
            {
                string sourceFile = txtFrom.Text;
                string destFolder = txtTo.Text;

                string fileName = Path.GetFileName(sourceFile);

                string destFile = Path.Combine(destFolder, fileName);

                File.Copy(sourceFile, destFile, true);

                MessageBox.Show("Файл успішно скопійовано!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CopyFile();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}