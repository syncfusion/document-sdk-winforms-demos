#region Copyright Syncfusion Inc. 2001-2017.
// Copyright Syncfusion Inc. 2001-2016. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion
using Syncfusion.Presentation;
using Syncfusion.OfficeChart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Syncfusion.Licensing;
using System.Reflection;

namespace CreatePresentation
{
    public partial class Form1 : Form
    {
        #region Private Members
        private System.Windows.Forms.Button btnCreatePresn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
         /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        #endregion

        # region Constructor
        public Form1()
        {
            //
            // Required for Windows Form Designer support
            //            
            InitializeComponent();            
            this.MinimizeBox = true;
            Application.EnableVisualStyles();
        }
        /// <summary>
        /// Helper method to find a syncfusion license key from the Common folder
        /// </summary>
        /// <param name="fileName">File name of the syncfusion license key</param>
        /// <returns></returns>
        public static string FindLicenseKey()
        {
            string licenseKeyFile = "..\\common\\SyncfusionLicense.txt";
            for (int n = 0; n < 20; n++)
            {
                if (!System.IO.File.Exists(licenseKeyFile))
                {
                    licenseKeyFile = @"..\" + licenseKeyFile;
                    continue;
                }
                return File.ReadAllText(licenseKeyFile);
            }
            return string.Empty;
        }
        #endregion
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnCreatePresn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnCreatePresn
            // 
            this.btnCreatePresn.Location = new System.Drawing.Point(259, 181);
            this.btnCreatePresn.Name = "btnCreatePresn";
            this.btnCreatePresn.Size = new System.Drawing.Size(122, 27);
            this.btnCreatePresn.TabIndex = 0;
            this.btnCreatePresn.Text = "Generate Document";
            this.btnCreatePresn.UseVisualStyleBackColor = true;
            this.btnCreatePresn.Click += new System.EventHandler(this.btnCreatePresn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(381, 97);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(379, 42);
            this.label1.TabIndex = 27;
            this.label1.Text = "Click the button to view the presentation generated by Essential Presentation.\r\nP" +
    "lease note that Microsoft PowerPoint viewer is required to view the \r\nresultant " +
    "Presentation.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 231);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnCreatePresn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Comments";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        [STAThread]
        static void Main()
        {
            SyncfusionLicenseProvider.RegisterLicense(FindLicenseKey());
            Application.Run(new Form1());
        }


        private void btnCreatePresn_Click(object sender, EventArgs e)
        {
            string input = @"..\..\..\..\..\..\common\Data\Presentation\Images.pptx";
#if NETCore
            input = @"..\..\..\..\..\..\..\common\Data\Presentation\Images.pptx";
#endif
            IPresentation presentation = Presentation.Open(input);
            AddModernComments(presentation);
            //Saves the presentation
            presentation.Save("Comments.pptx");

            if (MessageBox.Show("Do you want to view the generated Presentation?", "Presentation Created",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
#if !NETCore
                System.Diagnostics.Process.Start("Comments.pptx");
#else
                System.Diagnostics.Process process = new System.Diagnostics.Process();
                process.StartInfo = new System.Diagnostics.ProcessStartInfo("Comments.pptx")
                {
                    UseShellExecute = true
                };
                process.Start();
#endif
                this.Close();
            }
        }

        private void AddModernComments(IPresentation presentation)
        {
            ISlide slide1 = presentation.Slides[0];
            IShape shape1 = (IShape)slide1.Shapes[0];
            shape1.Left = 1.27 * 72;
            shape1.Top = 0.85 * 72;
            shape1.Width = 10.86 * 72;
            shape1.Height = 3.74 * 72;

            //Adds modern comment to particular slide item.
            IComment shapeComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1",
                "Fill the background of the shape with Blue color.", DateTime.Now, shape1);

            string shapeText = "Essential Presentation Library";
            string selectedText = "Essential Presentation";
            int expectedSelectionStart = shapeText.IndexOf(selectedText, StringComparison.Ordinal);

            ITextBody textFrame = shape1.TextBody;
            IParagraph paragraph = textFrame.Paragraphs[0];
            paragraph.HorizontalAlignment = HorizontalAlignmentType.Left;
            paragraph.Text = shapeText;
            paragraph.Font.CapsType = TextCapsType.All;
            paragraph.Font.FontName = "Calibri Light (Headings)";
            paragraph.Font.FontSize = 54;
            paragraph.Font.Color = ColorObject.Black;

            //Adds modern comment to particular text.
            IComment textComment = slide1.Comments.Add(0.5, 0.04, "Author1", "A1",
                "Essential Presentation is available from 13.1 versions of Essential Studio.", DateTime.Now, shape1);
            textComment.TextSelectionStart = expectedSelectionStart;
            textComment.TextSelectionLength = selectedText.Length;

            //Author2 add reply to a parent comment.
            slide1.Comments.Add("Author2", "A2", "Does it support rendering of slides as images or PDF?", DateTime.Now, textComment);
            //Author1 add reply to a parent comment.
            slide1.Comments.Add("Author1", "A1", "Yes, you may render slides as images and PDF.", DateTime.Now, textComment);

            //Marks the comment status as Resolved.
            textComment.ModernCommentStatus = ModernCommentStatus.Resolved;

            //Adds a picture to the slide.
#if !NETCore
            Stream imageStream = File.Open(@"..\..\..\..\..\..\common\Images\Presentation\CycleLogo.jpg", FileMode.Open);
#else
            Stream imageStream = File.Open(@"..\..\..\..\..\..\..\common\Images\Presentation\CycleLogo.jpg", FileMode.Open);
#endif
            IPicture picture = slide1.Shapes.AddPicture(imageStream, 608, 355, 328, 123);
            imageStream.Close();

            //Adds comment to the slide item - Image.
            slide1.Comments.Add(0.5, 0.04, "Author1", "A1",
                "Replace the current image with 'Person with Tab' image", DateTime.Now, picture);

            ISlide slide2 = presentation.Slides.Add(SlideLayoutType.Blank);

            IPresentationChart chart = slide2.Shapes.AddChart(230, 80, 500, 400);
            chart.ChartTitle = "Sales Analysis";

            chart.ChartData.SetValue(1, 2, "Jan");
            chart.ChartData.SetValue(1, 3, "Feb");
            chart.ChartData.SetValue(1, 4, "March");

            chart.ChartData.SetValue(2, 1, 2010);
            chart.ChartData.SetValue(2, 2, 60);
            chart.ChartData.SetValue(2, 3, 70);
            chart.ChartData.SetValue(2, 4, 80);

            chart.ChartData.SetValue(3, 1, 2011);
            chart.ChartData.SetValue(3, 2, 80);
            chart.ChartData.SetValue(3, 3, 70);
            chart.ChartData.SetValue(3, 4, 60);

            chart.ChartData.SetValue(4, 1, 2012);
            chart.ChartData.SetValue(4, 2, 60);
            chart.ChartData.SetValue(4, 3, 70);
            chart.ChartData.SetValue(4, 4, 80);

            IOfficeChartSerie serieJan = chart.Series.Add("Jan");
            serieJan.Values = chart.ChartData[2, 2, 4, 2];
            IOfficeChartSerie serieFeb = chart.Series.Add("Feb");
            serieFeb.Values = chart.ChartData[2, 3, 4, 3];
            IOfficeChartSerie serieMarch = chart.Series.Add("March");
            serieMarch.Values = chart.ChartData[2, 4, 4, 4];

            chart.PrimaryCategoryAxis.CategoryLabels = chart.ChartData[2, 1, 4, 1];
            chart.ChartType = OfficeChartType.Column_Clustered_3D;

            //Adds comment to the slide item - Chart.
            slide2.Comments.Add(0.35, 0.04, "Author2", "A2", "Do all 3D-chart types support in Presentation library?",
                DateTime.Now, slide2.Shapes[0]);
        }
    }
}
