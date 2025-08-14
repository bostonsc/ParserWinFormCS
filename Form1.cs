using System;
using System.IO;
using System.Windows.Forms;

namespace RemoveTextWinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Title = "Select a pcf file";
                    openFileDialog.Filter = "PCF Files (*.pcf)|*.pcf|All Files (*.*)|*.*";
                    openFileDialog.RestoreDirectory = true;

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog.FileName;
                        string text = File.ReadAllText(filePath);
                        textBox1.Text = text;

                        // Replace the target text
                        string newText = text.Replace("BOMCOLUMN_", "");

                        // Create new file name
                        string directory = Path.GetDirectoryName(filePath);
                        string filenameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
                        string extension = Path.GetExtension(filePath);
                        string newFilePath = Path.Combine(directory, filenameWithoutExt + "_FIXED" + extension);

                        // Save new file
                        File.WriteAllText(newFilePath, newText);

                        lblStatus.Text = $"File processed successfully!\nSaved as: {newFilePath}";
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
            }
        }
    }
}
