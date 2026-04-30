namespace SimplePaint
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAppName = new Label();
            gbxRect = new GroupBox();
            btnCircle = new Button();
            btnRectangle = new Button();
            btnLine = new Button();
            gbxColor = new GroupBox();
            cmbColor = new ComboBox();
            gbxLine = new GroupBox();
            trbLineWidth = new TrackBar();
            btnOpenFile = new Button();
            btnSaveFile = new Button();
            picCanvas = new PictureBox();
            gbxRect.SuspendLayout();
            gbxColor.SuspendLayout();
            gbxLine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            SuspendLayout();
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("맑은 고딕", 18F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblAppName.ForeColor = Color.Blue;
            lblAppName.Location = new Point(34, 30);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(314, 65);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Simple Paint";
            // 
            // gbxRect
            // 
            gbxRect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            gbxRect.Controls.Add(btnCircle);
            gbxRect.Controls.Add(btnRectangle);
            gbxRect.Controls.Add(btnLine);
            gbxRect.Location = new Point(28, 116);
            gbxRect.Name = "gbxRect";
            gbxRect.Size = new Size(360, 176);
            gbxRect.TabIndex = 1;
            gbxRect.TabStop = false;
            gbxRect.Text = "도형 선택";
            // 
            // btnCircle
            // 
            btnCircle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCircle.Image = Properties.Resources.btnImg__1_;
            btnCircle.ImageAlign = ContentAlignment.TopCenter;
            btnCircle.Location = new Point(232, 58);
            btnCircle.Margin = new Padding(5);
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(120, 100);
            btnCircle.TabIndex = 4;
            btnCircle.Text = "원";
            btnCircle.TextAlign = ContentAlignment.BottomCenter;
            btnCircle.UseVisualStyleBackColor = true;
            // 
            // btnRectangle
            // 
            btnRectangle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRectangle.Image = Properties.Resources.btnImg__2_;
            btnRectangle.ImageAlign = ContentAlignment.TopCenter;
            btnRectangle.Location = new Point(119, 58);
            btnRectangle.Margin = new Padding(5);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(107, 100);
            btnRectangle.TabIndex = 4;
            btnRectangle.Text = "사각형";
            btnRectangle.TextAlign = ContentAlignment.BottomCenter;
            btnRectangle.UseVisualStyleBackColor = true;
            // 
            // btnLine
            // 
            btnLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLine.Image = Properties.Resources.btnImg__3_;
            btnLine.ImageAlign = ContentAlignment.TopCenter;
            btnLine.Location = new Point(6, 58);
            btnLine.Margin = new Padding(5);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(107, 100);
            btnLine.TabIndex = 4;
            btnLine.Text = "직선";
            btnLine.TextAlign = ContentAlignment.BottomCenter;
            btnLine.UseVisualStyleBackColor = true;
            // 
            // gbxColor
            // 
            gbxColor.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            gbxColor.Controls.Add(cmbColor);
            gbxColor.Location = new Point(404, 116);
            gbxColor.Name = "gbxColor";
            gbxColor.Size = new Size(257, 158);
            gbxColor.TabIndex = 2;
            gbxColor.TabStop = false;
            gbxColor.Text = "색 선택";
            // 
            // cmbColor
            // 
            cmbColor.FormattingEnabled = true;
            cmbColor.Items.AddRange(new object[] { "Black 검정", "Red 빨강", "Blue 파랑", "Green 녹색" });
            cmbColor.Location = new Point(18, 67);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(221, 40);
            cmbColor.TabIndex = 0;
            // 
            // gbxLine
            // 
            gbxLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            gbxLine.Controls.Add(trbLineWidth);
            gbxLine.Location = new Point(682, 116);
            gbxLine.Name = "gbxLine";
            gbxLine.Size = new Size(278, 158);
            gbxLine.TabIndex = 3;
            gbxLine.TabStop = false;
            gbxLine.Text = "선 두께";
            // 
            // trbLineWidth
            // 
            trbLineWidth.Location = new Point(19, 58);
            trbLineWidth.Name = "trbLineWidth";
            trbLineWidth.Size = new Size(253, 90);
            trbLineWidth.TabIndex = 0;
            // 
            // btnOpenFile
            // 
            btnOpenFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOpenFile.Location = new Point(975, 174);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(107, 90);
            btnOpenFile.TabIndex = 4;
            btnOpenFile.Text = "열기";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // btnSaveFile
            // 
            btnSaveFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveFile.Location = new Point(1108, 174);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(107, 90);
            btnSaveFile.TabIndex = 4;
            btnSaveFile.Text = "저장";
            btnSaveFile.UseVisualStyleBackColor = true;
            btnSaveFile.Click += btnSaveFile_Click;
            // 
            // picCanvas
            // 
            picCanvas.BackColor = Color.White;
            picCanvas.Dock = DockStyle.Bottom;
            picCanvas.Location = new Point(30, 291);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(1214, 333);
            picCanvas.SizeMode = PictureBoxSizeMode.AutoSize;
            picCanvas.TabIndex = 5;
            picCanvas.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1274, 654);
            Controls.Add(picCanvas);
            Controls.Add(btnSaveFile);
            Controls.Add(btnOpenFile);
            Controls.Add(gbxLine);
            Controls.Add(gbxColor);
            Controls.Add(gbxRect);
            Controls.Add(lblAppName);
            Name = "Form1";
            Padding = new Padding(30);
            Text = "Simple Paint v1.0";
            gbxRect.ResumeLayout(false);
            gbxColor.ResumeLayout(false);
            gbxLine.ResumeLayout(false);
            gbxLine.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAppName;
        private GroupBox gbxRect;
        private GroupBox gbxColor;
        private GroupBox gbxLine;
        private Button btnOpenFile;
        private Button btnSaveFile;
        private Button btnCircle;
        private Button btnRectangle;
        private Button btnLine;
        private ComboBox cmbColor;
        private TrackBar trbLineWidth;
        private PictureBox picCanvas;
    }
}
