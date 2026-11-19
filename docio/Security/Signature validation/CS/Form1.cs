#region Copyright Syncfusion Inc. 2001 - 2019
//
//  Copyright Syncfusion Inc. 2001 - 2019. All rights reserved.
//
//  Use of this code is subject to the terms of our license.
//  A copy of the current license can be obtained at any time by e-mailing
//  licensing@syncfusion.com. Any infringement will be prosecuted under
//  applicable laws.
//
#endregion

using System;
using System.ComponentModel;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.Licensing;
using Syncfusion.Office;
using Syncfusion.Windows.Forms;
using Syncfusion.Windows.Forms.Tools;

namespace EssentialDocIOSamples
{
    public class Form1 : MetroForm
    {
        #region Private Members

        private IContainer components;

        private PictureBox pictureBox1;
        private Label descriptionLabel;

        private Label selectDocumentLabel;
        private Button chooseFileButton;
        private Label selectedFileLabel;

        private ButtonAdv validateSignatureButton;


        private TextBox validationResultTextBox;

        #endregion

        #region Constructor, Main and Dispose

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
#if NETCORE
            System.Text.Encoding.RegisterProvider(
                System.Text.CodePagesEncodingProvider.Instance);
#endif

            SyncfusionLicenseProvider.RegisterLicense(
                DemoCommon.FindLicenseKey());

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new Form1());
        }

        #endregion

        #region Windows Form Designer Generated Code

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();

            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(
                typeof(Form1));

            this.pictureBox1 =
                new System.Windows.Forms.PictureBox();

            this.descriptionLabel =
                new System.Windows.Forms.Label();

            this.selectDocumentLabel =
                new System.Windows.Forms.Label();

            this.chooseFileButton =
                new System.Windows.Forms.Button();

            this.selectedFileLabel =
                new System.Windows.Forms.Label();

            this.validateSignatureButton = new Syncfusion.Windows.Forms.ButtonAdv();

            this.validationResultTextBox =
                new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)
                (this.pictureBox1)).BeginInit();

            this.SuspendLayout();

            //
            // pictureBox1
            //

            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;

            this.pictureBox1.Image = ((System.Drawing.Image)(
                resources.GetObject("pictureBox1.Image")));

            this.pictureBox1.Location =
                new System.Drawing.Point(0, 0);

            this.pictureBox1.Name =
                "pictureBox1";

            this.pictureBox1.Size =
                new System.Drawing.Size(530, 82);

            this.pictureBox1.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.StretchImage;

            this.pictureBox1.TabIndex = 60;
            this.pictureBox1.TabStop = false;

            //
            // descriptionLabel
            //
            this.descriptionLabel.Font =
                new System.Drawing.Font(
                    "Verdana",
                    8.25F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(161)));

            this.descriptionLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.descriptionLabel.Location =
                new System.Drawing.Point(0, 85);

            this.descriptionLabel.Name =
                "descriptionLabel";

            this.descriptionLabel.Size =
                new System.Drawing.Size(525, 45);

            this.descriptionLabel.TabIndex = 68;

            this.descriptionLabel.Text =
                "Click the button to validate the digital signature using " +
                ".NET Word (DocIO) Library.";

            //
            // selectDocumentLabel
            //
            this.selectDocumentLabel.AutoSize = true;

            this.selectDocumentLabel.Font =
                new System.Drawing.Font(
                    "Verdana",
                    8.25F,
                    System.Drawing.FontStyle.Bold);

            this.selectDocumentLabel.Location =
                new System.Drawing.Point(15, 145);

            this.selectDocumentLabel.Text =
                "Select Document";

            //
            // chooseFileButton
            //
            this.chooseFileButton.Location =
                new System.Drawing.Point(15, 170);

            this.chooseFileButton.Name =
                "chooseFileButton";

            this.chooseFileButton.Size =
                new System.Drawing.Size(80, 23);

            this.chooseFileButton.TabIndex = 3;

            this.chooseFileButton.Text =
                "Choose File";

            this.chooseFileButton.UseVisualStyleBackColor = true;

            this.chooseFileButton.Click +=
                new System.EventHandler(
                    this.ChooseFileButton_Click);

            //
            // selectedFileLabel
            //
            this.selectedFileLabel.AutoSize = true;

            this.selectedFileLabel.Location =
                new System.Drawing.Point(105, 175);

            this.selectedFileLabel.Name =
                "selectedFileLabel";

            this.selectedFileLabel.Size =
                new System.Drawing.Size(76, 13);

            this.selectedFileLabel.TabIndex = 4;

            this.selectedFileLabel.Text =
                "No file chosen";

            //
            // validateSignatureButton
            //
            this.validateSignatureButton.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));

            this.validateSignatureButton.Appearance =
                Syncfusion.Windows.Forms.ButtonAppearance.Metro;

            this.validateSignatureButton.BackColor =
                System.Drawing.Color.FromArgb(17, 158, 218);

            this.validateSignatureButton.BeforeTouchSize =
                new System.Drawing.Size(125, 22);

            this.validateSignatureButton.BorderStyleAdv =
                Syncfusion.Windows.Forms.ButtonAdvBorderStyle.Dashed;

            this.validateSignatureButton.ComboEditBackColor =
                System.Drawing.Color.Silver;

            this.validateSignatureButton.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.25F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.validateSignatureButton.ForeColor =
                System.Drawing.Color.White;

            this.validateSignatureButton.KeepFocusRectangle =
                false;

            this.validateSignatureButton.Location =
                new System.Drawing.Point(385, 205);

            this.validateSignatureButton.Name =
                "validateSignatureButton";

            this.validateSignatureButton.Office2007ColorScheme =
                Syncfusion.Windows.Forms.Office2007Theme.Managed;

            this.validateSignatureButton.Size =
                new System.Drawing.Size(125, 22);

            this.validateSignatureButton.TabIndex = 5;

            this.validateSignatureButton.Text =
                "Validate Signature";

            this.validateSignatureButton.ThemeName =
                "Metro";

            this.validateSignatureButton.UseVisualStyle =
                true;

            this.validateSignatureButton.Click +=
                new System.EventHandler(
                    this.ValidateSignatureButton_Click);

            //
            // validationResultTextBox
            //
            this.validationResultTextBox.BackColor =
                System.Drawing.Color.White;

            this.validationResultTextBox.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.25F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.validationResultTextBox.Location =
                new System.Drawing.Point(8, 240);

            this.validationResultTextBox.Multiline =
                true;

            this.validationResultTextBox.Name =
                "validationResultTextBox";

            this.validationResultTextBox.ReadOnly =
                true;

            this.validationResultTextBox.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;

            this.validationResultTextBox.Size =
                new System.Drawing.Size(514, 220);

            this.validationResultTextBox.TabIndex =
                6;

            //
            // Form1
            //
            this.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.25F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(6F, 13F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.White;

            this.BorderColor =
                System.Drawing.Color.FromArgb(17, 158, 218);

            this.ClientSize =
                new System.Drawing.Size(530, 470);

            this.Controls.Add(this.validationResultTextBox);
            this.Controls.Add(this.validateSignatureButton);
            this.Controls.Add(this.selectedFileLabel);
            this.Controls.Add(this.chooseFileButton);
            this.Controls.Add(this.selectDocumentLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.pictureBox1);

            this.DropShadow = true;

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.Icon =
                ((System.Drawing.Icon)(
                    resources.GetObject("$this.Icon")));

            this.MaximizeBox = false;

            this.Name =
                "Form1";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "Digital Signature Validation";

            ((System.ComponentModel.ISupportInitialize)
                (this.pictureBox1)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        #region Events

        /// <summary>
        /// Browses and selects a DOCX document for signature validation.
        /// </summary>
        private void ChooseFileButton_Click(
            object sender,
            EventArgs e)
        {
            OpenFileDialog openFile =
                new OpenFileDialog();

            openFile.Filter =
                "Word documents (*.docx)|*.docx";

            openFile.Title =
                "Select a Word document";

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            selectedFileLabel.Text =
                openFile.SafeFileName;

            selectedFileLabel.Tag =
                openFile.FileName;

            validationResultTextBox.Clear();
        }

        /// <summary>
        /// Validates all digital signatures in the selected Word document.
        /// </summary>
        private void ValidateSignatureButton_Click(
            object sender,
            EventArgs e)
        {
            validationResultTextBox.Clear();

            if (selectedFileLabel.Tag == null)
            {
                validationResultTextBox.ForeColor =
                    Color.Red;

                validationResultTextBox.Text =
                    "Browse a DOCX document and then click the button to validate digital signature";

                return;
            }

            WordDocument document = null;

            try
            {
                string documentPath =
                    selectedFileLabel.Tag.ToString();

                document = new WordDocument(
                    documentPath,
                    FormatType.Docx);

                StringBuilder builder =
                    new StringBuilder();

                if (document.DigitalSignatures.Count > 0)
                {
                    builder.AppendLine(
                        "The following digital signatures were found in " +
                        selectedFileLabel.Text);

                    int index = 1;

                    foreach (
                        OfficeDigitalSignature signature
                        in document.DigitalSignatures)
                    {
                        bool isValid =
                            signature.IsValid;

                        builder.AppendLine();

                        builder.AppendLine(
                            string.Format(
                                "{0:D3}:",
                                index));

                        if (isValid)
                        {
                            builder.AppendLine(
                                "The signature is valid");
                        }
                        else
                        {
                            builder.AppendLine(
                                "The signature is invalid");
                        }

                        builder.AppendLine(
                            "Signed at : " +
                            signature.SigningTime);

                        builder.AppendLine(
                            "Subject name : " +
                            signature.Certificate.Subject);

                        builder.AppendLine(
                            "Issuer name : " +
                            signature.Certificate.Issuer);

                        builder.AppendLine(
                            "Valid From : " +
                            signature.Certificate.ValidFrom);

                        builder.AppendLine(
                            "Valid To : " +
                            signature.Certificate.ValidTo);

                        builder.AppendLine();

                        index++;
                    }
                }
                else
                {
                    builder.AppendLine(
                        "No digital signatures were found in " +
                        selectedFileLabel.Text);
                }

                validationResultTextBox.ForeColor =
                    Color.Black;

                validationResultTextBox.Text =
                    builder.ToString();


            }
            catch (Exception ex)
            {
                validationResultTextBox.ForeColor =
                    Color.Red;

                validationResultTextBox.Text =
                    ex.Message;



                MessageBox.Show(
                    ex.Message,
                    "Digital Signature Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (document != null)
                {
                    document.Close();
                }
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets the complete path of a common DocIO file.
        /// </summary>
        private string GetFullTemplatePath(
            string fileName,
            bool image)
        {
#if NETCORE
            string fullPath =
                @"..\..\..\..\..\..\..\Common\";
#else
            string fullPath =
                @"..\..\..\..\..\..\Common\";
#endif

            string folder =
                image ? "Images" : "Data";

            return string.Format(
                @"{0}{1}\DocIO\{2}",
                fullPath,
                folder,
                fileName);
        }

        #endregion
    }

    /// <summary>
    /// Represents a class used to retrieve the Syncfusion license key.
    /// </summary>
    public class DemoCommon
    {
        /// <summary>
        /// Finds the Syncfusion license key.
        /// </summary>
        public static string FindLicenseKey()
        {
            string licenseKeyFile =
                @"Common\SyncfusionLicense.txt";

            for (int n = 0; n < 20; n++)
            {
                if (!System.IO.File.Exists(
                    licenseKeyFile))
                {
                    licenseKeyFile =
                        @"..\" + licenseKeyFile;

                    continue;
                }

                return System.IO.File.ReadAllText(
                    licenseKeyFile);
            }

            return string.Empty;
        }
    }
}