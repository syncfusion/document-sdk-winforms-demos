using Syncfusion.Pdf;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LinearizedPDF_2005
{
    public partial class Form1 : MetroForm
    {
        public Form1()
        {
            InitializeComponent();
            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(GetFullTemplatePath("syncfusion.ico", true));
            this.MinimizeBox = true;
        }

        private void btnLinearizedPDF_Click(object sender, EventArgs e)
        {
            if ((string)this.textBox1.Tag != String.Empty)
            {
                try
                {
                    // FILE SIZE LIMIT (10 MB)
                    const long MAX_FILE_SIZE = 10 * 1024 * 1024;
                    FileInfo fileInfo = new FileInfo((string)textBox1.Tag);
                    if (fileInfo.Length > MAX_FILE_SIZE)
                    {
                        MessageBox.Show(string.Format("The uploaded PDF file exceeds the maximum allowed size of 10 MB. File size: {0:F2} MB.", fileInfo.Length / (1024.0 * 1024.0)),
                            "File too large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Load the PDF document
                    PdfLoadedDocument document = new PdfLoadedDocument((string)textBox1.Tag);

                    // Enable linearization for the PDF document
                    document.FileStructure.IsLinearized = true;

                    // Save the linearized PDF file with the input filename
                    string outputFileName = Path.GetFileName((string)textBox1.Tag);
                    document.Save(outputFileName);
                    document.Close(true);

                    // Message box confirmation to view the created document
                        if (MessageBox.Show("Do you want to view the linearized PDF file?", "File has been created", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        try
                        {
#if NETCORE
                            System.Diagnostics.Process process = new System.Diagnostics.Process();
                            process.StartInfo = new System.Diagnostics.ProcessStartInfo(outputFileName)
                            {
                                UseShellExecute = true
                            };
                            process.Start();
#else
                    System.Diagnostics.Process.Start(outputFileName);
#endif
                            // Exit
                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                    else
                        this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error occurred", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Browse a PDF document and click the button to linearize it.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.textBox1.Text = "PDF_Succinctly.pdf";
            this.textBox1.Tag = Application.StartupPath + @"..\..\..\..\..\..\..\Common\Data\PDF\PDF_Succinctly.pdf";
        }

        private void browse_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Application.StartupPath + @"..\..\..\..\..\..\..\Common\Data\PDF\";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "PDF files (*.PDF)|*.pdf";
            DialogResult result = openFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.textBox1.Text = openFileDialog1.SafeFileName;
                this.textBox1.Tag = openFileDialog1.FileName;
            }
        }

        /// <summary>
        /// Gets the full path of the PDF template or image.
        /// </summary>
        /// <param name="fileName">Name of the file</param>
        /// <param name="image">True if image</param>
        /// <returns>Path of the file</returns>
        private string GetFullTemplatePath(string fileName, bool image)
        {
#if NETCORE
            string fullPath = @"..\..\..\..\..\..\..\Common\";
#else
            string fullPath = @"..\..\..\..\..\..\Common\";
#endif
            string folder = image ? "Images" : "Data";

            return string.Format(@"{0}{1}\PDF\{2}", fullPath, folder, fileName);
        }
    }
}
