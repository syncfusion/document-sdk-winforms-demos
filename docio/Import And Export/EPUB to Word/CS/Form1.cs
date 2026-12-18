#region Copyright Syncfusion Inc. 2001 - 2017
//
//  Copyright Syncfusion Inc. 2001 - 2017. All rights reserved.
//
//  Use of this code is subject to the terms of our license.
//  A copy of the current license can be obtained at any time by e-mailing
//  licensing@syncfusion.com. Any infringement will be prosecuted under
//  applicable laws. 
//
#endregion
using System;
using System.ComponentModel;
using System.Windows.Forms;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIO;
using Syncfusion.Windows.Forms;
using System.IO;

namespace EPUBToWord
{
    public partial class Form1 : MetroForm
    {
        OpenFileDialog openFileDialog1 = new OpenFileDialog();

        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Application.StartupPath + @"..\..\..\..\..\..\..\Common\Data\DocIO\";
            openFileDialog1.Filter = "EPUB Documents(*.epub)|*.epub";

            openFileDialog1.FileName = "";
            DialogResult result = openFileDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.textBox1.Text = openFileDialog1.SafeFileName;
                this.textBox1.Tag = openFileDialog1.FileName;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Default input file used when no file is chosen
            this.textBox1.Text = "EPUBToWord.epub";
            this.textBox1.Tag = Application.StartupPath + @"..\..\..\..\..\..\..\Common\Data\DocIO\EPUBToWord.epub";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputPath = this.textBox1.Tag as string;
            if (string.IsNullOrEmpty(inputPath))
            {
                MessageBoxAdv.Show("Browse a EPUB document and then click the button to convert as a Word document");
                return;
            }
            if (!string.Equals(Path.GetExtension(inputPath), ".epub", StringComparison.OrdinalIgnoreCase))
            {
                MessageBoxAdv.Show("Please choose EPUB format document to convert to Word");
                return;
            }
            try
            {
                //Open the EPUB document to convert to Word
                WordDocument document = new WordDocument(inputPath, FormatType.EPub);

                //The output file is named after the input document
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + ".docx";
                document.Save(outputFileName, FormatType.Docx);

                document.Close();

                //Message box confirmation to view the created document.
                if (MessageBoxAdv.Show("Do you want to view the generated Word document?", "Document has been created", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    try
                    {
                        //Launching the MS Word file using the default Application.[MS Word Or Free WordViewer]
#if NETCORE
                        System.Diagnostics.Process process = new System.Diagnostics.Process();
                        process.StartInfo = new System.Diagnostics.ProcessStartInfo(outputFileName) { UseShellExecute = true };
                        process.Start();
#else
                        System.Diagnostics.Process.Start(outputFileName);
#endif
                        this.Close();
                    }
                    catch (Win32Exception)
                    {
                        MessageBoxAdv.Show("Microsoft Word Viewer or Microsoft Word is not installed in this system!", "Status");
                    }
                    catch (Exception ex)
                    {
                        MessageBoxAdv.Show(ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                }
            }
            catch (Exception)
            {
                MessageBoxAdv.Show("The input document could not be processed, could you please email the document to support@syncfusion.com for troubleshooting?", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
