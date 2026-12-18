#region Copyright Syncfusion Inc. 2001 - 2026
//
//  Copyright Syncfusion Inc. 2001 - 2026. All rights reserved.
//
//  Use of this code is subject to the terms of our license.
//  A copy of the current license can be obtained at any time by e-mailing
//  licensing@syncfusion.com. Any infringement will be prosecuted under
//  applicable laws. 
//
#endregion

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Syncfusion.Licensing;
using Syncfusion.Office;
using Syncfusion.Windows.Forms;
using Syncfusion.XlsIO;
using InvoiceColor = System.Drawing.Color;

namespace EssentialXlsIOSamples
{
    /// <summary>
    /// Demonstrates how to digitally sign Excel workbooks using XlsIO.
    /// </summary>
    public class DigitalSignature : MetroForm
    {
        #region Fields
        private RadioButton rdbXmlDsig;
        private RadioButton rdbXades;
        private Button btnCreate;
        private Button btnSourceBrowse;
        private Button btnCertificateBrowse;
        private Button btnSign;
        private TextBox txtSource;
        private TextBox txtCertificate;
        private TextBox txtPassword;
        private TextBox txtComment;
        #endregion

        #region Constructor
        public DigitalSignature()
        {
            InitializeComponent();
        }
        #endregion

        #region Initialization
        private void InitializeComponent()
        {
            this.Text = "Digital Signature";
            this.ClientSize = new Size(700, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);

            Label description = new Label();
            description.Text = "Click the button to create and digitally sign an Excel workbook using the .NET Excel (XlsIO) Library. " +
                               "Please note that a valid certificate is required to digitally sign the workbook.";
            description.SetBounds(20, 50, 660, 40);

            GroupBox settingsBox = new GroupBox();
            settingsBox.Text = "Signature Settings";
            settingsBox.SetBounds(20, 100, 660, 60);

            Label standard = new Label();
            standard.Text = "Signature Standard :";
            standard.SetBounds(15, 26, 130, 20);
            rdbXmlDsig = new RadioButton();
            rdbXmlDsig.Text = "XML-DSig";
            rdbXmlDsig.Checked = true;
            rdbXmlDsig.SetBounds(155, 24, 90, 24);
            rdbXades = new RadioButton();
            rdbXades.Text = "XAdES";
            rdbXades.SetBounds(255, 24, 90, 24);
            settingsBox.Controls.AddRange(new Control[] { standard, rdbXmlDsig, rdbXades });

            GroupBox newBox = new GroupBox();
            newBox.Text = "Sign new Excel workbook";
            newBox.SetBounds(20, 175, 660, 90);
            Label newInfo = new Label();
            newInfo.Text = "Create a new Excel workbook and digitally sign it using the selected signature settings.";
            newInfo.SetBounds(15, 24, 630, 20);
            btnCreate = new Button();
            btnCreate.Text = "Create and Sign Excel Workbook";
            btnCreate.SetBounds(15, 50, 240, 28);
            btnCreate.Click += new EventHandler(btnCreate_Click);
            newBox.Controls.AddRange(new Control[] { newInfo, btnCreate });

            GroupBox existingBox = new GroupBox();
            existingBox.Text = "Sign existing Excel workbook";
            existingBox.SetBounds(20, 280, 660, 220);

            txtSource = CreateReadOnlyBox(150, 28);
            btnSourceBrowse = CreateBrowseButton(existingBox, "Source", 30, "Choose File", txtSource);
            btnSourceBrowse.Click += new EventHandler(btnSourceBrowse_Click);

            txtCertificate = CreateReadOnlyBox(150, 68);
            btnCertificateBrowse = CreateBrowseButton(existingBox, "Certificate", 70, "Choose Certificate", txtCertificate);
            btnCertificateBrowse.Click += new EventHandler(btnCertificateBrowse_Click);

            Label passwordLabel = new Label();
            passwordLabel.Text = "Password";
            passwordLabel.SetBounds(15, 112, 100, 20);
            txtPassword = new TextBox();
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.SetBounds(150, 108, 250, 24);

            Label commentLabel = new Label();
            commentLabel.Text = "Comment";
            commentLabel.SetBounds(15, 146, 100, 20);
            txtComment = new TextBox();
            txtComment.SetBounds(150, 142, 250, 24);

            btnSign = new Button();
            btnSign.Text = "Sign Excel Workbook";
            btnSign.SetBounds(15, 180, 200, 28);
            btnSign.Click += new EventHandler(btnSign_Click);

            existingBox.Controls.AddRange(new Control[] { txtSource, txtCertificate, passwordLabel, txtPassword, commentLabel, txtComment, btnSign });

            this.Controls.AddRange(new Control[] { description, settingsBox, newBox, existingBox });
        }

        private TextBox CreateReadOnlyBox(int x, int y)
        {
            TextBox box = new TextBox();
            box.ReadOnly = true;
            box.Text = "No file chosen";
            box.SetBounds(x + 160, y, 330, 24);
            return box;
        }

        private Button CreateBrowseButton(GroupBox parent, string labelText, int y, string buttonText, TextBox box)
        {
            Label label = new Label();
            label.Text = labelText;
            label.SetBounds(15, y - 2, 100, 20);
            Button button = new Button();
            button.Text = buttonText;
            button.SetBounds(150, y - 4, 150, 28);
            parent.Controls.Add(label);
            parent.Controls.Add(button);
            return button;
        }
        #endregion

        #region Events
        private string sourcePath = string.Empty;
        private string certificatePath = string.Empty;

        private void btnSourceBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Excel Workbooks (*.xlsx)|*.xlsx";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    sourcePath = dialog.FileName;
                    txtSource.Text = Path.GetFileName(sourcePath);
                }
            }
        }

        private void btnCertificateBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Certificate (*.pfx)|*.pfx";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    certificatePath = dialog.FileName;
                    txtCertificate.Text = Path.GetFileName(certificatePath);
                }
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                using (ExcelEngine excelEngine = new ExcelEngine())
                {
                    IApplication application = excelEngine.Excel;
                    application.DefaultVersion = ExcelVersion.Xlsx;

                    IWorkbook workbook = application.Workbooks.Create(1);
                    IWorksheet worksheet = workbook.Worksheets[0];
                    worksheet.Name = "Invoice";
                    worksheet.IsGridLinesVisible = false;
                    InvoiceColor accent = InvoiceColor.FromArgb(31, 78, 121);
                    InvoiceColor light = InvoiceColor.FromArgb(221, 235, 247);
                    InvoiceColor text = InvoiceColor.FromArgb(64, 64, 64);

                    worksheet.Range["A:A"].ColumnWidth = 6;
                    worksheet.Range["B:B"].ColumnWidth = 34;
                    worksheet.Range["C:C"].ColumnWidth = 10;
                    worksheet.Range["D:D"].ColumnWidth = 14;
                    worksheet.Range["E:E"].ColumnWidth = 16;
                    worksheet.Range["A1:E40"].CellStyle.Font.FontName = "Calibri";
                    worksheet.Range["A1:E40"].CellStyle.Font.RGBColor = text;

                    // Banner
                    worksheet.Range["A1:E1"].Merge();
                    worksheet.Range["A1"].Text = "INVOICE";
                    worksheet.Range["A1:E1"].CellStyle.Color = accent;
                    worksheet.Range["A1"].CellStyle.Font.Bold = true;
                    worksheet.Range["A1"].CellStyle.Font.Size = 26;
                    worksheet.Range["A1"].CellStyle.Font.RGBColor = InvoiceColor.White;
                    worksheet.Range["A1"].CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    worksheet.Range["A1"].CellStyle.VerticalAlignment = ExcelVAlign.VAlignCenter;
                    worksheet.SetRowHeight(1, 42);

                    // Company and invoice details
                    worksheet.Range["A3"].Text = "Adventure Works Cycles";
                    worksheet.Range["A3"].CellStyle.Font.Bold = true;
                    worksheet.Range["A3"].CellStyle.Font.Size = 14;
                    worksheet.Range["A4"].Text = "123 Market Street, Seattle, WA 98101";
                    worksheet.Range["A5"].Text = "billing@adventure-works.com";
                    worksheet.Range["D3"].Text = "Invoice No:";
                    worksheet.Range["E3"].Text = "INV-2025-0042";
                    worksheet.Range["D4"].Text = "Date:";
                    worksheet.Range["E4"].DateTime = new DateTime(2025, 6, 15);
                    worksheet.Range["E4"].NumberFormat = "mmm dd, yyyy";
                    worksheet.Range["D5"].Text = "Due Date:";
                    worksheet.Range["E5"].DateTime = new DateTime(2025, 7, 15);
                    worksheet.Range["E5"].NumberFormat = "mmm dd, yyyy";
                    worksheet.Range["D3:D5"].CellStyle.Font.Bold = true;
                    worksheet.Range["E3:E5"].HorizontalAlignment = ExcelHAlign.HAlignRight;

                    // Bill to
                    worksheet.Range["A7:E7"].Merge();
                    worksheet.Range["A7"].Text = "BILL TO";
                    worksheet.Range["A7:E7"].CellStyle.Color = light;
                    worksheet.Range["A7"].CellStyle.Font.Bold = true;
                    worksheet.Range["A7"].CellStyle.Font.RGBColor = accent;
                    worksheet.Range["A8"].Text = "Contoso Ltd.";
                    worksheet.Range["A8"].CellStyle.Font.Bold = true;
                    worksheet.Range["A9"].Text = "45 Park Avenue, New York, NY 10016";
                    worksheet.Range["A10"].Text = "accounts@contoso.com";

                    // Items table
                    string[] headers = { "#", "Description", "Qty", "Unit Price", "Amount" };
                    for (int i = 0; i < headers.Length; i++)
                        worksheet.Range[12, i + 1].Text = headers[i];
                    IRange header = worksheet.Range["A12:E12"];
                    header.CellStyle.Color = accent;
                    header.CellStyle.Font.Bold = true;
                    header.CellStyle.Font.RGBColor = InvoiceColor.White;
                    header.CellStyle.HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    worksheet.SetRowHeight(12, 24);

                    object[,] items =
                    {
                        { "Mountain Bike MB-200", 2, 850.00 },
                        { "Road Helmet (Large)", 4, 59.99 },
                        { "Cycling Gloves", 4, 24.50 },
                        { "Water Bottle Set", 6, 12.75 },
                        { "Annual Maintenance Service", 1, 180.00 }
                    };
                    int row = 13;
                    for (int i = 0; i < items.GetLength(0); i++, row++)
                    {
                        worksheet.Range[row, 1].Number = i + 1;
                        worksheet.Range[row, 2].Text = (string)items[i, 0];
                        worksheet.Range[row, 3].Number = (int)items[i, 1];
                        worksheet.Range[row, 4].Number = (double)items[i, 2];
                        worksheet.Range[row, 5].Formula = $"C{row}*D{row}";
                        IRange itemRow = worksheet.Range[$"A{row}:E{row}"];
                        if (i % 2 == 1)
                            itemRow.CellStyle.Color = InvoiceColor.FromArgb(245, 248, 252);
                        itemRow.Borders[ExcelBordersIndex.EdgeBottom].LineStyle = ExcelLineStyle.Hair;
                        itemRow.Borders[ExcelBordersIndex.EdgeBottom].Color = ExcelKnownColors.Grey_25_percent;
                    }
                    int last = row - 1;
                    worksheet.Range[$"A13:A{last}"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    worksheet.Range[$"C13:C{last}"].HorizontalAlignment = ExcelHAlign.HAlignCenter;
                    worksheet.Range[$"D13:E{last + 4}"].NumberFormat = "$#,##0.00";
                    IBorder bottom = worksheet.Range[$"A{last}:E{last}"].Borders[ExcelBordersIndex.EdgeBottom];
                    bottom.LineStyle = ExcelLineStyle.Thin;
                    bottom.Color = ExcelKnownColors.Grey_25_percent;

                    // Totals
                    int t = last + 2;
                    worksheet.Range[$"D{t}"].Text = "Subtotal";
                    worksheet.Range[$"E{t}"].Formula = $"SUM(E13:E{last})";
                    worksheet.Range[$"D{t + 1}"].Text = "Tax (8%)";
                    worksheet.Range[$"E{t + 1}"].Formula = $"E{t}*0.08";
                    worksheet.Range[$"D{t + 2}"].Text = "Total Due";
                    worksheet.Range[$"E{t + 2}"].Formula = $"E{t}+E{t + 1}";
                    IRange total = worksheet.Range[$"A{t + 2}:E{t + 2}"];
                    total.CellStyle.Color = light;
                    total.CellStyle.Font.Bold = true;
                    total.CellStyle.Font.Size = 13;
                    total.CellStyle.Font.RGBColor = accent;
                    worksheet.Range[$"D{t}:D{t + 2}"].HorizontalAlignment = ExcelHAlign.HAlignRight;

                    // Notes
                    int n = t + 4;
                    worksheet.Range[$"A{n}"].Text = "Payment Terms";
                    worksheet.Range[$"A{n}"].CellStyle.Font.Bold = true;
                    worksheet.Range[$"A{n}"].CellStyle.Font.RGBColor = accent;
                    worksheet.Range[$"A{n + 1}"].Text = "Payment is due within 30 days. Please include the invoice number with your payment.";
                    worksheet.Range[$"A{n + 3}"].Text = "Thank you for your business!";
                    worksheet.Range[$"A{n + 3}"].CellStyle.Font.Bold = true;
                    worksheet.Range[$"A{n + 3}"].CellStyle.Font.Italic = true;

                    worksheet.UsedRange.AutofitRows();
                    worksheet.SetRowHeight(1, 42);
                    worksheet.PageSetup.FitToPagesWide = 1;
                    worksheet.PageSetup.FitToPagesTall = 1;

                    worksheet.EnableSheetCalculations();
                    worksheet.Calculate();

                    SignAndSave(workbook, GetFullTemplatePath("Certificate.pfx"), "password123", "DigitalSignature.xlsx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(sourcePath) || string.IsNullOrEmpty(certificatePath))
            {
                MessageBox.Show("Please choose an Excel workbook and a certificate.",
                    "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (ExcelEngine excelEngine = new ExcelEngine())
                {
                    IApplication application = excelEngine.Excel;
                    application.DefaultVersion = ExcelVersion.Xlsx;

                    IWorkbook workbook = application.Workbooks.Open(sourcePath);
                    SignAndSave(workbook, certificatePath, txtPassword.Text, "SignedWorkbook.xlsx");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetFullTemplatePath(string fileName)
        {
#if NETCORE
            string fullPath = @"..\..\..\..\..\..\..\Common\";
#else
            string fullPath = @"..\..\..\..\..\..\Common\";
#endif
            return fullPath + @"Data\XlsIO\" + fileName;
        }

        private void SignAndSave(IWorkbook workbook, string certificateFile, string password, string outputFile)
        {
            OfficeDigitalSignatureCertificate certificate =
                new OfficeDigitalSignatureCertificate(certificateFile, password);

            SignatureSettings settings = new SignatureSettings();
            settings.XmlDsigLevel = rdbXmlDsig.Checked ? XmlDsigLevel.XmlDSig : XmlDsigLevel.XAdEsEpes;
            if (!string.IsNullOrEmpty(txtComment.Text))
                settings.Comments = txtComment.Text;

            workbook.AddDigitalSignature(certificate, settings);
            workbook.SaveAs(outputFile);
            workbook.Close();

            if (MessageBox.Show("Do you want to view the signed Excel workbook?", "Workbook Signed",
                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(outputFile) { UseShellExecute = true });
            }
        }
        #endregion

        #region Main
        [STAThread]
        static void Main()
        {
            SyncfusionLicenseProvider.RegisterLicense(DemoCommon.FindLicenseKey());
            Application.EnableVisualStyles();
            Application.Run(new DigitalSignature());
        }
        #endregion
    }

    /// <summary>
    /// Represents a class that is used to find the licensing file for Syncfusion controls.
    /// </summary>
    public class DemoCommon
    {
        /// <summary>
        /// Finds the license key from the Common folder.
        /// </summary>
        public static string FindLicenseKey()
        {
            string licenseKeyFile = "common\\SyncfusionLicense.txt";
            for (int n = 0; n < 20; n++)
            {
                if (!File.Exists(licenseKeyFile))
                {
                    licenseKeyFile = @"..\" + licenseKeyFile;
                    continue;
                }
                return File.ReadAllText(licenseKeyFile);
            }
            return string.Empty;
        }
    }
}
