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
using System.Windows.Forms;

using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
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
        private ToolTip toolTip1;

        private PictureBox pictureBox1;
        private Label descriptionLabel;


        // Signature Settings
        private Panel signatureSettingsGroupBox;
        private Label signatureSettingsHeadingLabel;
        private GroupBox signatureStandardGroupBox;
        private GroupBox signatureTypeGroupBox;
        private Label signatureStandardLabel;
        private RadioButton xmlDsigRadioButton;
        private RadioButton xadesRadioButton;

        private Label signatureTypeLabel;
        private RadioButton invisibleRadioButton;
        private RadioButton visibleRadioButton;

        // Sign New Word Document
        private Panel newDocumentGroupBox;
        private Label newDocumentHeadingLabel;
        private ButtonAdv createAndSignButton;
        private Label newDocumentDescriptionLabel;
        private Label generateSaveAsLabel;
        private RadioButton generateDocxRadioButton;
        private RadioButton generatePdfRadioButton;

        // Sign Existing Word Document
        private Panel existingDocumentGroupBox;
        private Label existingDocumentHeadingLabel;
        private Label sourceLabel;
        private TextBox sourceTextBox;
        private Button sourceBrowseButton;
        private Label certificateHeadingLabel;
        private Label signatureHeadingLabel;

        private Label signatureImageLabel;
        private TextBox signatureImageTextBox;
        private Button signatureImageBrowseButton;

        private Label certificateLabel;
        private TextBox certificateTextBox;
        private Button certificateBrowseButton;

        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Label passwordHelpLabel;

        private Label commentLabel;
        private TextBox commentTextBox;

        private Label existingSaveAsLabel;
        private RadioButton existingDocxRadioButton;
        private RadioButton existingPdfRadioButton;

        private ButtonAdv signDocumentButton;

        // Status
        private TextBox debugTextBox;

        #endregion
        #region Constructor, Main and Dispose

        public Form1()
        {
            // Required for Windows Form Designer support.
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
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);

            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.descriptionLabel = new System.Windows.Forms.Label();

            this.signatureSettingsGroupBox = new System.Windows.Forms.Panel();
            this.signatureSettingsHeadingLabel = new System.Windows.Forms.Label();
            this.signatureStandardGroupBox = new System.Windows.Forms.GroupBox();
            this.signatureTypeGroupBox = new System.Windows.Forms.GroupBox();
            this.signatureStandardLabel = new System.Windows.Forms.Label();
            this.xmlDsigRadioButton = new System.Windows.Forms.RadioButton();
            this.xadesRadioButton = new System.Windows.Forms.RadioButton();

            this.signatureTypeLabel = new System.Windows.Forms.Label();
            this.invisibleRadioButton = new System.Windows.Forms.RadioButton();
            this.visibleRadioButton = new System.Windows.Forms.RadioButton();

            this.newDocumentHeadingLabel = new System.Windows.Forms.Label();
            this.newDocumentDescriptionLabel = new System.Windows.Forms.Label();
            this.newDocumentGroupBox = new System.Windows.Forms.Panel();
            this.createAndSignButton = new Syncfusion.Windows.Forms.ButtonAdv();
            this.generateSaveAsLabel = new System.Windows.Forms.Label();
            this.generateDocxRadioButton = new System.Windows.Forms.RadioButton();
            this.generatePdfRadioButton = new System.Windows.Forms.RadioButton();
            this.existingSaveAsLabel = new System.Windows.Forms.Label();
            this.existingDocxRadioButton = new System.Windows.Forms.RadioButton();
            this.existingPdfRadioButton = new System.Windows.Forms.RadioButton();

            this.existingDocumentHeadingLabel = new System.Windows.Forms.Label();
            this.existingDocumentGroupBox = new System.Windows.Forms.Panel();

            this.sourceLabel = new System.Windows.Forms.Label();
            this.sourceTextBox = new System.Windows.Forms.TextBox();
            this.sourceBrowseButton = new System.Windows.Forms.Button();
            this.certificateHeadingLabel = new System.Windows.Forms.Label();
            this.signatureHeadingLabel = new System.Windows.Forms.Label();
            this.signatureImageLabel = new System.Windows.Forms.Label();
            this.signatureImageTextBox = new System.Windows.Forms.TextBox();
            this.signatureImageBrowseButton = new System.Windows.Forms.Button();

            this.certificateLabel = new System.Windows.Forms.Label();
            this.certificateTextBox = new System.Windows.Forms.TextBox();
            this.certificateBrowseButton = new System.Windows.Forms.Button();

            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.passwordHelpLabel = new System.Windows.Forms.Label();

            this.commentLabel = new System.Windows.Forms.Label();
            this.commentTextBox = new System.Windows.Forms.TextBox();

            this.signDocumentButton = new Syncfusion.Windows.Forms.ButtonAdv();

            this.debugTextBox = new System.Windows.Forms.TextBox();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();

            this.signatureStandardGroupBox.SuspendLayout();
            this.signatureTypeGroupBox.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureBox1
            //
            this.pictureBox1.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pictureBox1.Image =
                ((System.Drawing.Image)(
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
            this.descriptionLabel.Font = new System.Drawing.Font(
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
                new System.Drawing.Size(525, 61);

            this.descriptionLabel.TabIndex = 68;

            this.descriptionLabel.Text =
                "Click the button to create and digitally sign a Word document using " +
                "the .NET Word (DocIO) Library. Please note that a valid certificate " +
                "is required to digitally sign the generated document.";

            //
            // signatureSettingsHeadingLabel
            //
            this.signatureSettingsHeadingLabel.Font =
                new System.Drawing.Font(
                "Verdana",
                8.25F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));

            this.signatureSettingsHeadingLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.signatureSettingsHeadingLabel.Location =
                new System.Drawing.Point(18, 120);

            this.signatureSettingsHeadingLabel.Name =
                "signatureSettingsHeadingLabel";

            this.signatureSettingsHeadingLabel.Size =
                new System.Drawing.Size(150, 24);

            this.signatureSettingsHeadingLabel.Text =
                "Signature Settings";

            this.signatureSettingsHeadingLabel.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            //
            // signatureSettingsGroupBox
            //
            this.signatureSettingsGroupBox.Controls.Add(this.signatureStandardLabel);
            this.signatureSettingsGroupBox.Controls.Add(this.signatureStandardGroupBox);

            this.signatureSettingsGroupBox.Controls.Add(this.signatureTypeLabel);
            this.signatureSettingsGroupBox.Controls.Add(this.signatureTypeGroupBox);

            this.signatureStandardGroupBox.Controls.Add(this.xmlDsigRadioButton);
            this.signatureStandardGroupBox.Controls.Add(this.xadesRadioButton);

            this.signatureTypeGroupBox.Controls.Add(this.invisibleRadioButton);
            this.signatureTypeGroupBox.Controls.Add(this.visibleRadioButton);

            this.signatureSettingsGroupBox.Location = new System.Drawing.Point(4, 144);

            this.signatureSettingsGroupBox.Name = "signatureSettingsGroupBox";

            this.signatureSettingsGroupBox.Size = new System.Drawing.Size(521, 75);

            this.signatureSettingsGroupBox.TabIndex = 2;

            //
            // signatureStandardLabel
            //
            this.signatureStandardLabel.AutoSize = true;

            this.signatureStandardLabel.Location =
                new System.Drawing.Point(15, 10);

            this.signatureStandardLabel.Name =
                "signatureStandardLabel";

            this.signatureStandardLabel.Size =
                new System.Drawing.Size(105, 13);

            this.signatureStandardLabel.TabIndex = 0;

            this.signatureStandardLabel.Text =
                "Signature Standard";


            //
            // signatureStandardGroupBox
            //
            this.signatureStandardGroupBox.Location =
                new System.Drawing.Point(190, 0);

            this.signatureStandardGroupBox.Name =
                "signatureStandardGroupBox";

            this.signatureStandardGroupBox.Size =
                new System.Drawing.Size(250, 35);

            this.signatureStandardGroupBox.TabIndex = 1;
            this.signatureStandardGroupBox.TabStop = false;


            //
            // xmlDsigRadioButton
            //
            this.xmlDsigRadioButton.AutoSize = true;
            this.xmlDsigRadioButton.Checked = true;

            this.xmlDsigRadioButton.Location =
                new System.Drawing.Point(9, 11);

            this.xmlDsigRadioButton.Name =
                "xmlDsigRadioButton";

            this.xmlDsigRadioButton.Size =
                new System.Drawing.Size(73, 17);

            this.xmlDsigRadioButton.TabIndex = 1;
            this.xmlDsigRadioButton.TabStop = true;
            this.xmlDsigRadioButton.Text = "XML-DSig";
            this.xmlDsigRadioButton.UseVisualStyleBackColor = true;

            //
            // xadesRadioButton
            //
            this.xadesRadioButton.AutoSize = true;

            this.xadesRadioButton.Location =
                new System.Drawing.Point(115, 11);

            this.xadesRadioButton.Name =
                "xadesRadioButton";

            this.xadesRadioButton.Size =
                new System.Drawing.Size(59, 17);

            this.xadesRadioButton.TabIndex = 2;
            this.xadesRadioButton.Text = "XAdES";
            this.xadesRadioButton.UseVisualStyleBackColor = true;

            //
            // signatureTypeLabel
            //
            this.signatureTypeLabel.AutoSize = true;

            this.signatureTypeLabel.Location =
                new System.Drawing.Point(15, 45);

            this.signatureTypeLabel.Name =
                "signatureTypeLabel";

            this.signatureTypeLabel.Size =
                new System.Drawing.Size(79, 13);

            this.signatureTypeLabel.TabIndex = 3;

            this.signatureTypeLabel.Text =
                "Signature Type";

            //
            // signatureTypeGroupBox
            //
            this.signatureTypeGroupBox.Location =
                new System.Drawing.Point(190, 35);

            this.signatureTypeGroupBox.Name =
                "signatureTypeGroupBox";

            this.signatureTypeGroupBox.Size =
                new System.Drawing.Size(250, 35);

            this.signatureTypeGroupBox.TabIndex = 4;
            this.signatureTypeGroupBox.TabStop = false;

            //
            // invisibleRadioButton
            //
            this.invisibleRadioButton.AutoSize = true;
            this.invisibleRadioButton.Checked = false;

            this.invisibleRadioButton.Location =
                new System.Drawing.Point(115, 11);

            this.invisibleRadioButton.Name =
                "invisibleRadioButton";

            this.invisibleRadioButton.Size =
                new System.Drawing.Size(64, 17);

            this.invisibleRadioButton.TabIndex = 4;
            this.invisibleRadioButton.TabStop = true;
            this.invisibleRadioButton.Text = "Invisible";
            this.invisibleRadioButton.CheckedChanged +=
                new System.EventHandler(
                    this.InvisibleRadioButton_CheckedChanged);
            this.invisibleRadioButton.UseVisualStyleBackColor = true;

            //
            // visibleRadioButton
            //
            this.visibleRadioButton.AutoSize = true;
            this.visibleRadioButton.Checked = true;

            this.visibleRadioButton.Location =
                new System.Drawing.Point(9, 11);

            this.visibleRadioButton.Name =
                "visibleRadioButton";

            this.visibleRadioButton.Size =
                new System.Drawing.Size(55, 17);

            this.visibleRadioButton.TabIndex = 5;
            this.visibleRadioButton.Text = "Visible";
            this.visibleRadioButton.UseVisualStyleBackColor = true;
            //
            // newDocumentHeadingLabel
            //
            this.newDocumentHeadingLabel.Font =
                new System.Drawing.Font(
                "Verdana",
                8.25F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));

            this.newDocumentHeadingLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.newDocumentHeadingLabel.Location =
                new System.Drawing.Point(18, 225);

            this.newDocumentHeadingLabel.Name =
                "newDocumentHeadingLabel";

            this.newDocumentHeadingLabel.Size =
                new System.Drawing.Size(190, 24);

            this.newDocumentHeadingLabel.Text =
                "Sign New Word Document";

            this.newDocumentHeadingLabel.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // newDocumentGroupBox
            //
            this.newDocumentGroupBox.Controls.Add(this.newDocumentDescriptionLabel);
            this.newDocumentGroupBox.Controls.Add(this.createAndSignButton);
            this.newDocumentGroupBox.Controls.Add(this.generateSaveAsLabel);
            this.newDocumentGroupBox.Controls.Add(this.generateDocxRadioButton);
            this.newDocumentGroupBox.Controls.Add(this.generatePdfRadioButton);


            this.newDocumentGroupBox.Location =
                new System.Drawing.Point(4, 249);

            this.newDocumentGroupBox.Name =
                "newDocumentGroupBox";

            this.newDocumentGroupBox.Size =
                new System.Drawing.Size(521, 72);
            this.newDocumentGroupBox.TabIndex = 3;
            //
            // generateSaveAsLabel
            //
            this.generateSaveAsLabel.AutoSize = true;
            this.generateSaveAsLabel.Location =
                new System.Drawing.Point(15, 48);
            this.generateSaveAsLabel.Name = "generateSaveAsLabel";
            this.generateSaveAsLabel.Size =
                new System.Drawing.Size(48, 13);
            this.generateSaveAsLabel.TabIndex = 1;
            this.generateSaveAsLabel.Text = "Save As";
            //
            // generateDocxRadioButton
            //
            this.generateDocxRadioButton.AutoSize = true;
            this.generateDocxRadioButton.Checked = true;
            this.generateDocxRadioButton.Location =
                new System.Drawing.Point(90, 46);
            this.generateDocxRadioButton.Name = "generateDocxRadioButton";
            this.generateDocxRadioButton.Size =
                new System.Drawing.Size(52, 17);
            this.generateDocxRadioButton.TabIndex = 2;
            this.generateDocxRadioButton.TabStop = true;
            this.generateDocxRadioButton.Text = "DOCX";
            this.generateDocxRadioButton.UseVisualStyleBackColor = true;
            //
            // generatePdfRadioButton
            //
            this.generatePdfRadioButton.AutoSize = true;
            this.generatePdfRadioButton.Location =
                new System.Drawing.Point(160, 46);
            this.generatePdfRadioButton.Name = "generatePdfRadioButton";
            this.generatePdfRadioButton.Size =
                new System.Drawing.Size(45, 17);
            this.generatePdfRadioButton.TabIndex = 3;
            this.generatePdfRadioButton.Text = "PDF";
            this.generatePdfRadioButton.UseVisualStyleBackColor = true;

            //
            // newDocumentDescriptionLabel
            //
            this.newDocumentDescriptionLabel.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.25F,
                    System.Drawing.FontStyle.Regular,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.newDocumentDescriptionLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.newDocumentDescriptionLabel.Location =
                new System.Drawing.Point(15, 8);

            this.newDocumentDescriptionLabel.Name =
                "newDocumentDescriptionLabel";

            this.newDocumentDescriptionLabel.Size =
                new System.Drawing.Size(330, 32);

            this.newDocumentDescriptionLabel.TabIndex = 0;

            this.newDocumentDescriptionLabel.Text =
                "Create a new Word document and digitally sign it using " +
                "the selected signature settings.";

            //
            // createAndSignButton
            //
            this.createAndSignButton.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));

            this.createAndSignButton.Appearance =
                Syncfusion.Windows.Forms.ButtonAppearance.Metro;

            this.createAndSignButton.BackColor =
                System.Drawing.Color.FromArgb(17, 158, 218);

            this.createAndSignButton.BeforeTouchSize =
                new System.Drawing.Size(165, 28);

            this.createAndSignButton.BorderStyleAdv =
                Syncfusion.Windows.Forms.ButtonAdvBorderStyle.Dashed;

            this.createAndSignButton.ComboEditBackColor =
                System.Drawing.Color.Silver;

            this.createAndSignButton.Font =
                new System.Drawing.Font(
                "Segoe UI",
                7.5F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));

            this.createAndSignButton.ForeColor =
                System.Drawing.Color.White;

            this.createAndSignButton.KeepFocusRectangle =
                false;

            this.createAndSignButton.Location =
                new System.Drawing.Point(350, 9);

            this.createAndSignButton.Name =
                "createAndSignButton";

            this.createAndSignButton.Office2007ColorScheme =
                Syncfusion.Windows.Forms.Office2007Theme.Managed;

            this.createAndSignButton.Size =
                new System.Drawing.Size(165, 28);

            this.createAndSignButton.TabIndex = 0;

            this.createAndSignButton.Text =
                "Generate Document";

            this.createAndSignButton.ThemeName =
                "Metro";

            this.createAndSignButton.UseVisualStyle =
                true;

            this.createAndSignButton.Click +=
                new System.EventHandler(
                    this.CreateAndSignButton_Click);

            //
            // existingDocumentHeadingLabel
            //
            this.existingDocumentHeadingLabel.Font =
                new System.Drawing.Font(
                "Verdana",
                8.25F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));

            this.existingDocumentHeadingLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.existingDocumentHeadingLabel.Location =
                new System.Drawing.Point(18, 314);

            this.existingDocumentHeadingLabel.Name =
                "existingDocumentHeadingLabel";

            this.existingDocumentHeadingLabel.Size =
                new System.Drawing.Size(210, 24);

            this.existingDocumentHeadingLabel.Text =
                "Sign Existing Word Document";

            this.existingDocumentHeadingLabel.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            //
            // existingDocumentGroupBox
            //
            this.existingDocumentGroupBox.Controls.Add(this.sourceLabel);
            this.existingDocumentGroupBox.Controls.Add(this.sourceTextBox);
            this.existingDocumentGroupBox.Controls.Add(this.sourceBrowseButton);
            this.existingDocumentGroupBox.Controls.Add(this.certificateHeadingLabel);
            this.existingDocumentGroupBox.Controls.Add(this.signatureHeadingLabel);
            this.existingDocumentGroupBox.Controls.Add(this.signatureImageLabel);
            this.existingDocumentGroupBox.Controls.Add(this.signatureImageTextBox);
            this.existingDocumentGroupBox.Controls.Add(this.signatureImageBrowseButton);
            this.existingDocumentGroupBox.Controls.Add(this.certificateLabel);
            this.existingDocumentGroupBox.Controls.Add(this.certificateTextBox);
            this.existingDocumentGroupBox.Controls.Add(this.certificateBrowseButton);
            this.existingDocumentGroupBox.Controls.Add(this.passwordLabel);
            this.existingDocumentGroupBox.Controls.Add(this.passwordTextBox);
            this.existingDocumentGroupBox.Controls.Add(this.passwordHelpLabel);
            this.existingDocumentGroupBox.Controls.Add(this.commentLabel);
            this.existingDocumentGroupBox.Controls.Add(this.commentTextBox);
            this.existingDocumentGroupBox.Controls.Add(this.existingSaveAsLabel);
            this.existingDocumentGroupBox.Controls.Add(this.existingDocxRadioButton);
            this.existingDocumentGroupBox.Controls.Add(this.existingPdfRadioButton);
            this.existingDocumentGroupBox.Controls.Add(this.signDocumentButton);

            this.existingDocumentGroupBox.Location =
                new System.Drawing.Point(4, 338);

            this.existingDocumentGroupBox.Name =
                "existingDocumentGroupBox";

            this.existingDocumentGroupBox.Size =
                new System.Drawing.Size(521, 160);

            this.existingDocumentGroupBox.TabIndex = 4;
            //
            // existingSaveAsLabel
            //
            this.existingSaveAsLabel.AutoSize = true;
            this.existingSaveAsLabel.Location =
                new System.Drawing.Point(15, 130);
            this.existingSaveAsLabel.Name = "existingSaveAsLabel";
            this.existingSaveAsLabel.Size =
                new System.Drawing.Size(48, 13);
            this.existingSaveAsLabel.TabIndex = 11;
            this.existingSaveAsLabel.Text = "Save As";
            //
            // existingDocxRadioButton
            //
            this.existingDocxRadioButton.AutoSize = true;
            this.existingDocxRadioButton.Checked = true;
            this.existingDocxRadioButton.Location =
                new System.Drawing.Point(90, 128);
            this.existingDocxRadioButton.Name = "existingDocxRadioButton";
            this.existingDocxRadioButton.Size =
                new System.Drawing.Size(52, 17);
            this.existingDocxRadioButton.TabIndex = 12;
            this.existingDocxRadioButton.TabStop = true;
            this.existingDocxRadioButton.Text = "DOCX";
            this.existingDocxRadioButton.UseVisualStyleBackColor = true;
            //
            // existingPdfRadioButton
            //
            this.existingPdfRadioButton.AutoSize = true;
            this.existingPdfRadioButton.Location =
                new System.Drawing.Point(160, 128);
            this.existingPdfRadioButton.Name = "existingPdfRadioButton";
            this.existingPdfRadioButton.Size =
                new System.Drawing.Size(45, 17);
            this.existingPdfRadioButton.TabIndex = 13;
            this.existingPdfRadioButton.Text = "PDF";
            this.existingPdfRadioButton.UseVisualStyleBackColor = true;
            //
            // sourceLabel
            //
            this.sourceLabel.AutoSize = true;
            this.sourceLabel.Location =
                new System.Drawing.Point(15, 10);
            this.sourceLabel.Name = "sourceLabel";
            this.sourceLabel.Size =
                new System.Drawing.Size(41, 13);
            this.sourceLabel.TabIndex = 0;
            this.sourceLabel.Text = "Source";

            //
            // sourceTextBox
            //
            this.sourceTextBox.Location = new System.Drawing.Point(90, 7);
            this.sourceTextBox.Name = "sourceTextBox";
            this.sourceTextBox.ReadOnly = true;
            this.sourceTextBox.BackColor = System.Drawing.Color.White;
            this.sourceTextBox.Size = new System.Drawing.Size(235, 20);
            this.sourceTextBox.TabIndex = 1;

            //
            // sourceBrowseButton
            //
            this.sourceBrowseButton.Location =
                new System.Drawing.Point(327, 6);
            this.sourceBrowseButton.Name =
                "sourceBrowseButton";
            this.sourceBrowseButton.Size =
                new System.Drawing.Size(20, 20);
            this.sourceBrowseButton.TabIndex = 2;
            this.sourceBrowseButton.Text = "...";
            this.sourceBrowseButton.UseVisualStyleBackColor = true;

            this.sourceBrowseButton.Click +=
                new System.EventHandler(
                    this.SourceBrowseButton_Click);
            //
            // certificateHeadingLabel
            //
            this.certificateHeadingLabel.AutoSize = true;

            this.certificateHeadingLabel.Font =
                new System.Drawing.Font(
            "Verdana",
            8.25F,
            System.Drawing.FontStyle.Bold,
            System.Drawing.GraphicsUnit.Point,
            ((byte)(0)));

            this.certificateHeadingLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.certificateHeadingLabel.Location =
                new System.Drawing.Point(15, 43);

            this.certificateHeadingLabel.Name =
                "certificateHeadingLabel";

            this.certificateHeadingLabel.Text =
                "Certificate";

            //
            // signatureHeadingLabel
            //
            this.signatureHeadingLabel.AutoSize = true;

            this.signatureHeadingLabel.Font =
                new System.Drawing.Font(
                "Verdana",
                8.25F,
                System.Drawing.FontStyle.Bold,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(0)));

            this.signatureHeadingLabel.ForeColor =
                System.Drawing.SystemColors.ControlText;

            this.signatureHeadingLabel.Location =
                new System.Drawing.Point(365, 43);

            this.signatureHeadingLabel.Name =
                "signatureHeadingLabel";

            this.signatureHeadingLabel.Text =
                "Signature";

            //
            // signatureImageLabel
            //
            this.signatureImageLabel.AutoSize = true;
            this.signatureImageLabel.Location =
                new System.Drawing.Point(285, 68);
            this.signatureImageLabel.Name =
                "signatureImageLabel";
            this.signatureImageLabel.Text =
                "Image";

            //
            // signatureImageTextBox
            //
            this.signatureImageTextBox.Location = new System.Drawing.Point(330, 65);
            this.signatureImageTextBox.Name = "signatureImageTextBox";
            this.signatureImageTextBox.ReadOnly = true;
            this.signatureImageTextBox.BackColor = System.Drawing.Color.White;
            this.signatureImageTextBox.Size = new System.Drawing.Size(170, 20);

            //
            // signatureImageBrowseButton
            //
            this.signatureImageBrowseButton.Location =
                new System.Drawing.Point(500, 64);
            this.signatureImageBrowseButton.Name =
                "signatureImageBrowseButton";
            this.signatureImageBrowseButton.Size =
                new System.Drawing.Size(20, 20);
            this.signatureImageBrowseButton.Text =
                "...";
            this.signatureImageBrowseButton.UseVisualStyleBackColor = true;

            this.signatureImageBrowseButton.Click +=
                new System.EventHandler(
                    this.SignatureImageBrowseButton_Click);

            //
            // certificateLabel
            //
            this.certificateLabel.AutoSize = true;
            this.certificateLabel.Location =
                new System.Drawing.Point(15, 68);
            this.certificateLabel.Name = "certificateLabel";
            this.certificateLabel.Size =
                new System.Drawing.Size(54, 13);
            this.certificateLabel.TabIndex = 3;
            this.certificateLabel.Text = "Certificate";

            //
            // certificateTextBox
            //
            this.certificateTextBox.Location =
                new System.Drawing.Point(90, 65);
            this.certificateTextBox.Name =
                "certificateTextBox";
            this.certificateTextBox.ReadOnly = true;
            this.certificateTextBox.BackColor = System.Drawing.Color.White;
            this.certificateTextBox.Size =
                new System.Drawing.Size(160, 20);
            this.certificateTextBox.TabIndex = 4;

            //
            // certificateBrowseButton
            //
            this.certificateBrowseButton.Location =
                new System.Drawing.Point(255, 64);
            this.certificateBrowseButton.Name =
                "certificateBrowseButton";
            this.certificateBrowseButton.Size =
                new System.Drawing.Size(20, 20);
            this.certificateBrowseButton.TabIndex = 5;
            this.certificateBrowseButton.Text = "...";
            this.certificateBrowseButton.UseVisualStyleBackColor = true;

            this.certificateBrowseButton.Click +=
                new System.EventHandler(
                    this.CertificateBrowseButton_Click);
            //
            // passwordLabel
            //
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location =
                new System.Drawing.Point(15, 98);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size =
                new System.Drawing.Size(53, 13);
            this.passwordLabel.TabIndex = 6;
            this.passwordLabel.Text = "Password";

            //
            // passwordTextBox
            //
            this.passwordTextBox.Location =
                new System.Drawing.Point(90, 95);
            this.passwordTextBox.Name =
                "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.BackColor = System.Drawing.Color.White;
            this.passwordTextBox.Size =
                new System.Drawing.Size(160, 20);
            this.passwordTextBox.TabIndex = 7;

            //
            // passwordHelpLabel
            //
            this.passwordHelpLabel.BackColor =
                System.Drawing.Color.Transparent;

            this.passwordHelpLabel.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.passwordHelpLabel.Font =
                new System.Drawing.Font(
                    "Tahoma",
                    7F,
                    System.Drawing.FontStyle.Bold);

            this.passwordHelpLabel.ForeColor =
                System.Drawing.Color.DarkGoldenrod;

            this.passwordHelpLabel.Location =
                new System.Drawing.Point(255, 95);

            this.passwordHelpLabel.Name =
                "passwordHelpLabel";

            this.passwordHelpLabel.Size =
                new System.Drawing.Size(20, 15);

            this.passwordHelpLabel.Text =
                "?";

            this.passwordHelpLabel.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            //
            // commentLabel
            //
            this.commentLabel.AutoSize = true;
            this.commentLabel.Location =
                new System.Drawing.Point(285, 98);
            this.commentLabel.Name = "commentLabel";
            this.commentLabel.Size =
                new System.Drawing.Size(51, 13);
            this.commentLabel.TabIndex = 8;
            this.commentLabel.Text = "Comment";

            //
            // commentTextBox
            //
            this.commentTextBox.Location = new System.Drawing.Point(345, 95);
            this.commentTextBox.Name = "commentTextBox";
            this.commentTextBox.BackColor = System.Drawing.Color.White;
            this.commentTextBox.Size = new System.Drawing.Size(160, 20);
            this.commentTextBox.TabIndex = 9;
            //
            // signDocumentButton
            //
            this.signDocumentButton.Anchor =
                ((System.Windows.Forms.AnchorStyles)(
                    System.Windows.Forms.AnchorStyles.Top |
                    System.Windows.Forms.AnchorStyles.Right));

            this.signDocumentButton.Appearance =
                Syncfusion.Windows.Forms.ButtonAppearance.Metro;

            this.signDocumentButton.BackColor =
                System.Drawing.Color.FromArgb(17, 158, 218);

            this.signDocumentButton.BeforeTouchSize =
                new System.Drawing.Size(130, 28);

            this.signDocumentButton.BorderStyleAdv =
                Syncfusion.Windows.Forms.ButtonAdvBorderStyle.Dashed;

            this.signDocumentButton.ComboEditBackColor =
                System.Drawing.Color.Silver;

            this.signDocumentButton.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8.0F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.signDocumentButton.ForeColor =
                System.Drawing.Color.White;

            this.signDocumentButton.KeepFocusRectangle =
                false;

            this.signDocumentButton.Location =
                new System.Drawing.Point(350, 123);

            this.signDocumentButton.Name =
                "signDocumentButton";

            this.signDocumentButton.Office2007ColorScheme =
                Syncfusion.Windows.Forms.Office2007Theme.Managed;

            this.signDocumentButton.Size =
                new System.Drawing.Size(165, 28);

            this.signDocumentButton.TabIndex = 10;

            this.signDocumentButton.Text =
                "Generate Document";

            this.signDocumentButton.ThemeName =
                "Metro";

            this.signDocumentButton.UseVisualStyle =
                true;

            this.signDocumentButton.Click +=
                new System.EventHandler(
                    this.SignDocumentButton_Click);
            //
            // debugTextBox
            //
            this.debugTextBox.Dock = System.Windows.Forms.DockStyle.Bottom;

            this.debugTextBox.BackColor = System.Drawing.Color.White;

            this.debugTextBox.Font = new System.Drawing.Font(
                    "Microsoft Sans Serif",
                    8.25F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    ((byte)(0)));

            this.debugTextBox.Location = new System.Drawing.Point(0, 492);

            this.debugTextBox.Multiline = true;

            this.debugTextBox.Name = "debugTextBox";

            this.debugTextBox.ReadOnly = true;

            this.debugTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.debugTextBox.Size = new System.Drawing.Size(530, 60);

            this.debugTextBox.TabIndex = 5;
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
                new System.Drawing.Size(530, 552);

            this.Controls.Add(this.debugTextBox);
            this.Controls.Add(this.existingDocumentGroupBox);
            this.Controls.Add(this.existingDocumentHeadingLabel);
            this.Controls.Add(this.newDocumentGroupBox);
            this.Controls.Add(this.newDocumentHeadingLabel);
            this.Controls.Add(this.signatureSettingsGroupBox);
            this.Controls.Add(this.signatureSettingsHeadingLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.pictureBox1);

            this.DropShadow = true;

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.Icon = ((System.Drawing.Icon)(
                resources.GetObject("$this.Icon")));

            this.MaximizeBox = false;
            this.MinimizeBox = true;

            this.Name = "Form1";

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "Digital Signature";

            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();


            this.signatureStandardGroupBox.ResumeLayout(false);
            this.signatureStandardGroupBox.PerformLayout();

            this.signatureTypeGroupBox.ResumeLayout(false);
            this.signatureTypeGroupBox.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
        #region Events

        /// <summary>
        /// Browses and selects the source Word document to digitally sign.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SourceBrowseButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter = "Word documents (*.docx)|*.docx";
            openFile.Title = "Select a Word document";

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            sourceTextBox.Text = openFile.SafeFileName;
            sourceTextBox.Tag = openFile.FileName;
        }
        /// <summary>
        /// Browses and selects the digital certificate used to sign the Word document.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CertificateBrowseButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter = "Certificate files (*.pfx)|*.pfx";
            openFile.Title = "Select a certificate";

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            certificateTextBox.Text = openFile.SafeFileName;
            certificateTextBox.Tag = openFile.FileName;
        }

        /// <summary>
        /// Browses and selects the signature image.
        /// </summary>
        private void SignatureImageBrowseButton_Click(
            object sender,
            EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();

            openFile.Filter =
                "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            openFile.Title =
                "Select a signature image";

            if (openFile.ShowDialog() != DialogResult.OK)
                return;

            signatureImageTextBox.Text =
                openFile.SafeFileName;

            signatureImageTextBox.Tag =
                openFile.FileName;
        }

        /// <summary>
        /// Gets the XML digital signature level based on the selected
        /// signature standard.
        /// </summary>
        /// <returns>The selected XML digital signature level.</returns>
        private XmlDsigLevel GetXmlDsigLevel()
        {
            if (xmlDsigRadioButton.Checked)
                return XmlDsigLevel.XmlDSig;

            return XmlDsigLevel.XAdEsEpes;
        }
        /// <summary>
        /// Adds an invisible digital signature to the Word document.
        /// </summary>
        /// <param name="document">Word document to sign.</param>
        /// <param name="certificate">Digital signature certificate.</param>
        private void SignInvisibleDocument(
            WordDocument document,
            OfficeDigitalSignatureCertificate certificate,
            string comment)
        {
            SignatureSettings settings = new SignatureSettings
            {
                Comments = !string.IsNullOrEmpty(comment)
                    ? comment
                    : string.Empty,
                XmlDsigLevel = GetXmlDsigLevel()
            };

            document.AddDigitalSignature(
                certificate,
                settings);
        }
        /// <summary>
        /// Adds a signature line to the Word document.
        /// </summary>
        /// <param name="document">Word document.</param>
        private void AddSignatureLine(WordDocument document)
        {
            SignatureLineSettings settings = new SignatureLineSettings
            {
                Signer = "John Doe",
                SignerTitle = "Manager",
                Email = "john.doe@company.com",
                ShowDate = true
            };

            document.LastSection
                .AddParagraph()
                .AppendSignatureLine(settings, 192, 96);
        }
        /// <summary>
        /// Gets the picture that contains the signature line
        /// from the Word document.
        /// </summary>
        /// <param name="document">Word document.</param>
        /// <returns>Signature line picture.</returns>
        private WPicture GetSignatureLinePicture(WordDocument document)
        {
            WPicture picture = null;

            foreach (WSection section in document.Sections)
            {
                foreach (WParagraph paragraph in section.Paragraphs)
                {
                    foreach (Entity entity in paragraph.ChildEntities)
                    {
                        if (entity is WPicture currentPicture &&
                            currentPicture.IsSignatureLine)
                        {
                            picture = currentPicture;
                            break;
                        }
                    }

                    if (picture != null)
                        break;
                }

                if (picture != null)
                    break;
            }

            return picture;
        }
        /// <summary>
        /// Gets the signature image as a byte array.
        /// </summary>
        /// <param name="imagePath">Path of the signature image.</param>
        /// <returns>Signature image as byte array.</returns>
        private byte[] GetImageBytes(string imagePath)
        {
            return System.IO.File.ReadAllBytes(imagePath);
        }
        /// <summary>
        /// Adds a visible digital signature to the Word document.
        /// </summary>
        /// <param name="document">Word document to sign.</param>
        /// <param name="certificate">Digital signature certificate.</param>
        /// <param name="signatureImage">Signature image as byte array.</param>
        private void SignVisibleDocument(
     WordDocument document,
     OfficeDigitalSignatureCertificate certificate,
     byte[] signatureImage,
     string comment)
        {
            WPicture picture = GetSignatureLinePicture(document);

            if (picture == null)
                throw new Exception("Signature line not found.");

            SignatureSettings settings = new SignatureSettings
            {
                SignatureLineId = picture.SignatureLine.Id,
                SignTime = DateTime.Now,

                SignatureLineImage = signatureImage,

                Comments = !string.IsNullOrEmpty(comment)
                    ? comment
                    : string.Empty,

                XmlDsigLevel = GetXmlDsigLevel()
            };

            document.AddDigitalSignature(
                certificate,
                settings);
        }
        /// <summary>
        /// Appends the specified message to the status text box.
        /// </summary>
        /// <param name="message">Status message.</param>
        private void Debug(string message)
        {
            debugTextBox.AppendText(
                message + Environment.NewLine);
        }
        /// <summary>
        /// Creates a new Word document and digitally signs the document.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CreateAndSignButton_Click(object sender, EventArgs e)
        {
            debugTextBox.Clear();

            WordDocument document = null;
            string outputFileName = string.Empty;

            try
            {
                Debug("Creating Word document ...");

                // Creates a new Word document.
                document = new WordDocument();

                // Adds a new section.
                IWSection section = document.AddSection();

                // Gets the section body.
                WTextBody body = section.Body;

                // Adds the document title.
                IWTextRange textRange =
                    body.AddParagraph().AppendText("INVOICE");

                textRange.CharacterFormat.Bold = true;
                textRange.CharacterFormat.FontSize = 24;

                body.AddParagraph();

                // Adds sample content.
                textRange = body.AddParagraph().AppendText(
                    "This invoice has been generated for the goods and services " +
                    "provided as per our agreement.\r\n" +
                    "We value your business and look forward to serving you again " +
                    "in the future.");

                body.AddParagraph();

                Debug("Word document created successfully.");
                Debug("Loading digital signature certificate ...");

                // Creates the digital signature certificate.
                OfficeDigitalSignatureCertificate certificate =
                    new OfficeDigitalSignatureCertificate(
                        GetFullTemplatePath("Certificate.pfx", false),
                        "password123");

                Debug("Certificate loaded successfully.");
                Debug("Signing Word document ...");

                if (invisibleRadioButton.Checked)
                {
                    // Adds an invisible digital signature.
                    SignInvisibleDocument(document, certificate, string.Empty);
                }
                else
                {
                    // Adds a signature line for visible signature.
                    AddSignatureLine(document);

                    // Gets the signature image.
                    byte[] signatureImage = GetImageBytes(
                        GetFullTemplatePath("Signature.png", true));

                    // Adds a visible digital signature.
                    SignVisibleDocument(document, certificate, signatureImage, string.Empty);
                }

                Debug("Word document signed successfully.");
                // Saves the digitally signed document as DOCX or PDF.
                outputFileName = SaveSignedDocument(document, generatePdfRadioButton.Checked);

                Debug("Document saved successfully.");
            }
            catch (Exception ex)
            {
                Debug("Error: Unable to digitally sign the Word document.");
                Debug("Exception: " + ex.Message);

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            finally
            {
                if (document != null)
                {
                    document.Close();
                }
            }
            ShowGeneratedDocument(outputFileName);
        }
        /// <summary>
        /// Digitally signs an existing Word document.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SignDocumentButton_Click(object sender, EventArgs e)
        {
            debugTextBox.Clear();

            // Checks whether the required inputs are provided.
            if (sourceTextBox.Tag == null ||
                certificateTextBox.Tag == null ||
                string.IsNullOrEmpty(passwordTextBox.Text))
            {
                MessageBox.Show(
                    "Please select a Word document, certificate, and enter the password.",
                    "Required Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            WordDocument document = null;
            string outputFileName = string.Empty;

            try
            {
                Debug("Loading Word document ...");

                // Loads the selected Word document.
                document = new WordDocument(
                    sourceTextBox.Tag.ToString(),
                    FormatType.Docx);

                Debug("Word document loaded successfully.");
                Debug("Loading digital signature certificate ...");

                // Creates the digital signature certificate.
                OfficeDigitalSignatureCertificate certificate =
                    new OfficeDigitalSignatureCertificate(
                        certificateTextBox.Tag.ToString(),
                        passwordTextBox.Text);

                Debug("Certificate loaded successfully.");
                Debug("Signing Word document ...");

                if (invisibleRadioButton.Checked)
                {
                    // Adds an invisible digital signature.
                    SignInvisibleDocument(document, certificate, commentTextBox.Text);
                }
                else
                {
                    // Adds a signature line for visible signature.
                    AddSignatureLine(document);

                    // Gets the signature image.
                    if (signatureImageTextBox.Tag == null)
                    {
                        MessageBox.Show(
                            "Please select a signature image.",
                            "Required Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        return;
                    }

                    byte[] signatureImage = GetImageBytes(
                        signatureImageTextBox.Tag.ToString());
                    // Adds a visible digital signature.
                    SignVisibleDocument(document, certificate, signatureImage, commentTextBox.Text);
                }

                Debug("Word document signed successfully.");
                // Saves the digitally signed document as DOCX or PDF.
                outputFileName = SaveSignedDocument(document, existingPdfRadioButton.Checked);

                Debug("Document saved successfully.");
            }
            catch (Exception ex)
            {
                Debug("Error: Unable to digitally sign the Word document.");
                Debug("Exception: " + ex.Message);

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            finally
            {
                if (document != null)
                {
                    document.Close();
                }
            }
            ShowGeneratedDocument(outputFileName);
        }
        /// <summary>
        /// Shows or hides the PDF options based on the selected signature
        /// type. PDF output is supported only for visible signatures.
        /// </summary>
        private void InvisibleRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            bool isVisible = !invisibleRadioButton.Checked;

            generatePdfRadioButton.Visible = isVisible;
            existingPdfRadioButton.Visible = isVisible;

            // Signature image controls visibility
            signatureImageLabel.Visible = isVisible;
            signatureImageTextBox.Visible = isVisible;
            signatureImageBrowseButton.Visible = isVisible;

            if (!isVisible)
            {
                // Switches back to DOCX if PDF was selected.
                generateDocxRadioButton.Checked = true;
                existingDocxRadioButton.Checked = true;
            }
        }
        /// <summary>
        /// Saves the signed Word document as DOCX, and optionally converts
        /// the saved document to PDF.
        /// </summary>
        /// <param name="document">Signed Word document.</param>
        /// <param name="saveAsPdf">True to save the output as PDF.</param>
        /// <returns>Name of the generated file.</returns>
        private string SaveSignedDocument(WordDocument document, bool saveAsPdf)
        {
            document.Save(
                "DigitalSignature.docx",
                FormatType.Docx);

            if (!saveAsPdf)
                return "DigitalSignature.docx";

            // Opens the signed DOCX again and converts it to PDF.
            WordDocument signedDocument = new WordDocument(
                "DigitalSignature.docx",
                FormatType.Docx);

            try
            {
                DocToPDFConverter converter = new DocToPDFConverter();

                Syncfusion.Pdf.PdfDocument pdfDocument =
                    converter.ConvertToPDF(signedDocument);

                pdfDocument.Save("DigitalSignature.pdf");
                pdfDocument.Close(true);
            }
            finally
            {
                signedDocument.Close();
            }

            return "DigitalSignature.pdf";
        }
        /// <summary>
        /// Asks the user whether to open the generated file and opens it.
        /// </summary>
        /// <param name="fileName">Name of the generated file.</param>
        private void ShowGeneratedDocument(string fileName)
        {
            bool isPdf = fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);

            // Message box confirmation to view the generated document.
            if (MessageBox.Show(
                isPdf
                    ? "Do you want to view the generated PDF document?"
                    : "Do you want to view the generated Word document?",
                isPdf
                    ? "PDF Document Created"
                    : "Word Document Created",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information) == DialogResult.Yes)
            {
#if NETCORE
                System.Diagnostics.Process process =
                    new System.Diagnostics.Process();

                process.StartInfo =
                    new System.Diagnostics.ProcessStartInfo(fileName)
                    {
                        UseShellExecute = true
                    };

                process.Start();
#else
                System.Diagnostics.Process.Start(fileName);
#endif
            }
        }
        /// <summary>
        /// Gets the full path of the DocIO template file or image.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="image">True if the file is an image.</param>
        /// <returns>Full path of the file.</returns>
        private string GetFullTemplatePath(string fileName, bool image)
        {
#if NETCORE
            string fullPath = @"..\..\..\..\..\..\..\Common\";
#else
            string fullPath = @"..\..\..\..\..\..\Common\";
#endif

            string folder = image ? "Images" : "Data";

            return string.Format(
                @"{0}{1}\DocIO\{2}",
                fullPath,
                folder,
                fileName);
        }
        #endregion
    }

    /// <summary>
    /// Represents a class used to find the Syncfusion license key.
    /// </summary>
    public class DemoCommon
    {
        /// <summary>
        /// Finds the license key from the Common folder.
        /// </summary>
        /// <returns>Syncfusion license key.</returns>
        public static string FindLicenseKey()
        {
            string licenseKeyFile =
                @"Common\SyncfusionLicense.txt";

            for (int n = 0; n < 20; n++)
            {
                if (!System.IO.File.Exists(licenseKeyFile))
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