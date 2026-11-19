namespace CompressExistingPDF
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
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
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button2 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.compressImage = new System.Windows.Forms.CheckBox();
            this.lblCompressImage = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.imageQuality = new System.Windows.Forms.ComboBox();
            this.enableJpxDecode = new System.Windows.Forms.CheckBox();
            this.lblJpxDecode = new System.Windows.Forms.Label();
            this.downSampleImages = new System.Windows.Forms.CheckBox();
            this.lblDownsample = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.downsampleAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblDownsampleAlgorithm = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.targetDpi = new System.Windows.Forms.NumericUpDown();
            this.lblTargetDpiHint = new System.Windows.Forms.Label();
            this.optimizeFont = new System.Windows.Forms.CheckBox();
            this.lblOptimizeFont = new System.Windows.Forms.Label();
            this.compressPageContents = new System.Windows.Forms.CheckBox();
            this.lblOptimizePageContents = new System.Windows.Forms.Label();
            this.removeMetadata = new System.Windows.Forms.CheckBox();
            this.lblRemoveMetadata = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.ods = new System.Windows.Forms.Label();
            this.cds = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.targetDpi)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            //
            // button1
            //
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Location = new System.Drawing.Point(340, 540);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(117, 24);
            this.button1.TabIndex = 25;
            this.button1.Text = "Compress PDF";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // label1
            //
            this.label1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(0, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(465, 45);
            this.label1.TabIndex = 26;
            this.label1.Text = "Click the button to view an PDF document generated by Essential PDF.  Please note" +
    " that Adobe Reader or its equivalent is required to view the resultant document." +
    "";
            //
            // pictureBox1
            //
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(469, 89);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 27;
            this.pictureBox1.TabStop = false;
            //
            // textBox1
            //
            this.textBox1.Location = new System.Drawing.Point(6, 27);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(408, 21);
            this.textBox1.TabIndex = 31;
            //
            // groupBox3
            //
            this.groupBox3.Controls.Add(this.textBox1);
            this.groupBox3.Controls.Add(this.button2);
            this.groupBox3.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(0, 140);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(465, 60);
            this.groupBox3.TabIndex = 32;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Choose a PDF file to compress";
            //
            // openFileDialog1
            //
            this.openFileDialog1.FileName = "openFileDialog1";
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(421, 27);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(37, 22);
            this.button2.TabIndex = 33;
            this.button2.Text = "...";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.compressImage);
            this.groupBox1.Controls.Add(this.lblCompressImage);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.imageQuality);
            this.groupBox1.Controls.Add(this.enableJpxDecode);
            this.groupBox1.Controls.Add(this.lblJpxDecode);
            this.groupBox1.Controls.Add(this.downSampleImages);
            this.groupBox1.Controls.Add(this.lblDownsample);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.downsampleAlgorithm);
            this.groupBox1.Controls.Add(this.lblDownsampleAlgorithm);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.targetDpi);
            this.groupBox1.Controls.Add(this.lblTargetDpiHint);
            this.groupBox1.Controls.Add(this.compressPageContents);
            this.groupBox1.Controls.Add(this.lblOptimizePageContents);
            this.groupBox1.Controls.Add(this.optimizeFont);
            this.groupBox1.Controls.Add(this.lblOptimizeFont);
            this.groupBox1.Controls.Add(this.removeMetadata);
            this.groupBox1.Controls.Add(this.lblRemoveMetadata);
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 205);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(465, 320);
            this.groupBox1.TabIndex = 39;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Compression Options";
            //
            // compressImage
            //
            this.compressImage.AutoSize = true;
            this.compressImage.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.compressImage.Location = new System.Drawing.Point(15, 18);
            this.compressImage.Name = "compressImage";
            this.compressImage.Size = new System.Drawing.Size(130, 17);
            this.compressImage.TabIndex = 0;
            this.compressImage.Text = "Compress Image";
            this.compressImage.UseVisualStyleBackColor = true;
            this.compressImage.CheckedChanged += new System.EventHandler(this.compressImage_CheckedChanged);
            //
            // lblCompressImage
            //
            this.lblCompressImage.AutoSize = false;
            this.lblCompressImage.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompressImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblCompressImage.Location = new System.Drawing.Point(35, 38);
            this.lblCompressImage.Name = "lblCompressImage";
            this.lblCompressImage.Size = new System.Drawing.Size(420, 12);
            this.lblCompressImage.TabIndex = 1;
            this.lblCompressImage.Text = "Re-encodes images at a lower quality to reduce file size.";
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(50, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Image Quality";
            //
            // imageQuality
            //
            this.imageQuality.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.imageQuality.FormattingEnabled = true;
            this.imageQuality.Location = new System.Drawing.Point(170, 65);
            this.imageQuality.Name = "imageQuality";
            this.imageQuality.Size = new System.Drawing.Size(80, 21);
            this.imageQuality.TabIndex = 3;
            //
            // enableJpxDecode
            //
            this.enableJpxDecode.AutoSize = true;
            this.enableJpxDecode.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enableJpxDecode.Location = new System.Drawing.Point(35, 100);
            this.enableJpxDecode.Name = "enableJpxDecode";
            this.enableJpxDecode.Size = new System.Drawing.Size(180, 17);
            this.enableJpxDecode.TabIndex = 4;
            this.enableJpxDecode.Text = "Use JPXDecode Compression";
            this.enableJpxDecode.UseVisualStyleBackColor = true;
            //
            // lblJpxDecode
            //
            this.lblJpxDecode.AutoSize = false;
            this.lblJpxDecode.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJpxDecode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblJpxDecode.Location = new System.Drawing.Point(55, 118);
            this.lblJpxDecode.Name = "lblJpxDecode";
            this.lblJpxDecode.Size = new System.Drawing.Size(400, 12);
            this.lblJpxDecode.TabIndex = 5;
            this.lblJpxDecode.Text = "Uses JPEG 2000 for smaller images. Very old PDF readers may not open the result.";
            //
            // downSampleImages
            //
            this.downSampleImages.AutoSize = true;
            this.downSampleImages.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.downSampleImages.Location = new System.Drawing.Point(35, 142);
            this.downSampleImages.Name = "downSampleImages";
            this.downSampleImages.Size = new System.Drawing.Size(195, 17);
            this.downSampleImages.TabIndex = 6;
            this.downSampleImages.Text = "Enable Image Downsampling";
            this.downSampleImages.UseVisualStyleBackColor = true;
            this.downSampleImages.CheckedChanged += new System.EventHandler(this.downSampleImages_CheckedChanged);
            //
            // lblDownsample
            //
            this.lblDownsample.AutoSize = false;
            this.lblDownsample.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDownsample.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblDownsample.Location = new System.Drawing.Point(55, 160);
            this.lblDownsample.Name = "lblDownsample";
            this.lblDownsample.Size = new System.Drawing.Size(400, 12);
            this.lblDownsample.TabIndex = 7;
            this.lblDownsample.Text = "Lowers the resolution of large images. This usually saves the most space.";
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(55, 182);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Target DPI";
            //
            // downsampleAlgorithm
            //
            this.downsampleAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.downsampleAlgorithm.FormattingEnabled = true;
            this.downsampleAlgorithm.Location = new System.Drawing.Point(170, 200);
            this.downsampleAlgorithm.Name = "downsampleAlgorithm";
            this.downsampleAlgorithm.Size = new System.Drawing.Size(140, 21);
            this.downsampleAlgorithm.TabIndex = 11;
            //
            // lblDownsampleAlgorithm
            //
            this.lblDownsampleAlgorithm.AutoSize = false;
            this.lblDownsampleAlgorithm.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDownsampleAlgorithm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblDownsampleAlgorithm.Location = new System.Drawing.Point(170, 225);
            this.lblDownsampleAlgorithm.Name = "lblDownsampleAlgorithm";
            this.lblDownsampleAlgorithm.Size = new System.Drawing.Size(280, 26);
            this.lblDownsampleAlgorithm.TabIndex = 12;
            this.lblDownsampleAlgorithm.Text = "High quality and slightly slower. Recommended for most documents.";
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(170, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Downsampling Algorithm";
            //
            // targetDpi
            //
            this.targetDpi.Location = new System.Drawing.Point(55, 200);
            this.targetDpi.Maximum = new decimal(new int[] {
            2400,
            0,
            0,
            0});
            this.targetDpi.Minimum = new decimal(new int[] {
            36,
            0,
            0,
            0});
            this.targetDpi.Name = "targetDpi";
            this.targetDpi.Size = new System.Drawing.Size(80, 21);
            this.targetDpi.TabIndex = 9;
            this.targetDpi.Value = new decimal(new int[] {
            150,
            0,
            0,
            0});
            //
            // lblTargetDpiHint
            //
            this.lblTargetDpiHint.AutoSize = false;
            this.lblTargetDpiHint.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTargetDpiHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblTargetDpiHint.Location = new System.Drawing.Point(55, 225);
            this.lblTargetDpiHint.Name = "lblTargetDpiHint";
            this.lblTargetDpiHint.Size = new System.Drawing.Size(115, 26);
            this.lblTargetDpiHint.TabIndex = 13;
            this.lblTargetDpiHint.Text = "72 DPI (Screen) · 150 DPI (Email) · 300 DPI (Print)";
            //
            // optimizeFont
            //
            this.optimizeFont.AutoSize = true;
            this.optimizeFont.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optimizeFont.Location = new System.Drawing.Point(190, 262);
            this.optimizeFont.Name = "optimizeFont";
            this.optimizeFont.Size = new System.Drawing.Size(104, 17);
            this.optimizeFont.TabIndex = 15;
            this.optimizeFont.Text = "Optimize Font";
            this.optimizeFont.UseVisualStyleBackColor = true;
            //
            // lblOptimizeFont
            //
            this.lblOptimizeFont.AutoSize = false;
            this.lblOptimizeFont.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOptimizeFont.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblOptimizeFont.Location = new System.Drawing.Point(190, 280);
            this.lblOptimizeFont.Name = "lblOptimizeFont";
            this.lblOptimizeFont.Size = new System.Drawing.Size(110, 26);
            this.lblOptimizeFont.TabIndex = 16;
            this.lblOptimizeFont.Text = "Embeds only the characters the document uses.";
            //
            // compressPageContents
            //
            this.compressPageContents.AutoSize = true;
            this.compressPageContents.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.compressPageContents.Location = new System.Drawing.Point(15, 262);
            this.compressPageContents.Name = "compressPageContents";
            this.compressPageContents.Size = new System.Drawing.Size(163, 17);
            this.compressPageContents.TabIndex = 14;
            this.compressPageContents.Text = "Optimize Page Contents";
            this.compressPageContents.UseVisualStyleBackColor = true;
            //
            // lblOptimizePageContents
            //
            this.lblOptimizePageContents.AutoSize = false;
            this.lblOptimizePageContents.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOptimizePageContents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblOptimizePageContents.Location = new System.Drawing.Point(15, 280);
            this.lblOptimizePageContents.Name = "lblOptimizePageContents";
            this.lblOptimizePageContents.Size = new System.Drawing.Size(145, 26);
            this.lblOptimizePageContents.TabIndex = 17;
            this.lblOptimizePageContents.Text = "Removes unused objects and optimizes page resources.";
            //
            // removeMetadata
            //
            this.removeMetadata.AutoSize = true;
            this.removeMetadata.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.removeMetadata.Location = new System.Drawing.Point(305, 262);
            this.removeMetadata.Name = "removeMetadata";
            this.removeMetadata.Size = new System.Drawing.Size(110, 17);
            this.removeMetadata.TabIndex = 18;
            this.removeMetadata.Text = "Remove Metadata";
            this.removeMetadata.UseVisualStyleBackColor = true;
            //
            // lblRemoveMetadata
            //
            this.lblRemoveMetadata.AutoSize = false;
            this.lblRemoveMetadata.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemoveMetadata.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(96)))), ((int)(((byte)(96)))));
            this.lblRemoveMetadata.Location = new System.Drawing.Point(305, 280);
            this.lblRemoveMetadata.Name = "lblRemoveMetadata";
            this.lblRemoveMetadata.Size = new System.Drawing.Size(140, 26);
            this.lblRemoveMetadata.TabIndex = 19;
            this.lblRemoveMetadata.Text = "Removes author, title, and other document details.";
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Original document size : ";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(174, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Compressed document size :";
            //
            // ods
            //
            this.ods.AutoSize = true;
            this.ods.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ods.Location = new System.Drawing.Point(205, 25);
            this.ods.Name = "ods";
            this.ods.Size = new System.Drawing.Size(41, 13);
            this.ods.TabIndex = 3;
            this.ods.Text = "";
            //
            // cds
            //
            this.cds.AutoSize = true;
            this.cds.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cds.Location = new System.Drawing.Point(205, 50);
            this.cds.Name = "cds";
            this.cds.Size = new System.Drawing.Size(41, 13);
            this.cds.TabIndex = 4;
            this.cds.Text = "";
            //
            // groupBox2
            //
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.cds);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.ods);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(0, 570);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(465, 75);
            this.groupBox2.TabIndex = 40;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Result";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(470, 655);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compress Existing PDF";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.targetDpi)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox compressImage;
        private System.Windows.Forms.Label lblCompressImage;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox imageQuality;
        private System.Windows.Forms.CheckBox enableJpxDecode;
        private System.Windows.Forms.Label lblJpxDecode;
        private System.Windows.Forms.CheckBox downSampleImages;
        private System.Windows.Forms.Label lblDownsample;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox downsampleAlgorithm;
        private System.Windows.Forms.Label lblDownsampleAlgorithm;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown targetDpi;
        private System.Windows.Forms.Label lblTargetDpiHint;
        private System.Windows.Forms.CheckBox optimizeFont;
        private System.Windows.Forms.Label lblOptimizeFont;
        private System.Windows.Forms.CheckBox compressPageContents;
        private System.Windows.Forms.Label lblOptimizePageContents;
        private System.Windows.Forms.CheckBox removeMetadata;
        private System.Windows.Forms.Label lblRemoveMetadata;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label ods;
        private System.Windows.Forms.Label cds;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}
