namespace LemonTranslate
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtApiUrl = new System.Windows.Forms.TextBox();
            this.lblApiUrl = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.lblApiKey = new System.Windows.Forms.Label();
            this.loadingSpinner = new System.Windows.Forms.PictureBox();
            this.middlePanel = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtTarget = new System.Windows.Forms.RichTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTranslateToChinese = new System.Windows.Forms.Button();
            this.btnTranslateToEnglish = new System.Windows.Forms.Button();
            this.txtSource = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loadingSpinner)).BeginInit();
            this.middlePanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.Controls.Add(this.lblStatus);
            this.topPanel.Controls.Add(this.btnSave);
            this.topPanel.Controls.Add(this.btnTest);
            this.topPanel.Controls.Add(this.txtModel);
            this.topPanel.Controls.Add(this.lblModel);
            this.topPanel.Controls.Add(this.txtApiUrl);
            this.topPanel.Controls.Add(this.lblApiUrl);
            this.topPanel.Controls.Add(this.txtApiKey);
            this.topPanel.Controls.Add(this.lblApiKey);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(10);
            this.topPanel.Size = new System.Drawing.Size(1182, 80);
            this.topPanel.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(734, 50);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 15);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "就绪";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(607, 43);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(121, 28);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "保存设置";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(480, 43);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(121, 28);
            this.btnTest.TabIndex = 4;
            this.btnTest.Text = "测试连接";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(537, 12);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(191, 25);
            this.txtModel.TabIndex = 3;
            this.txtModel.Text = "hunyuan-lite";
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(477, 15);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(45, 15);
            this.lblModel.TabIndex = 2;
            this.lblModel.Text = "模型:";
            // 
            // txtApiUrl
            // 
            this.txtApiUrl.Location = new System.Drawing.Point(97, 12);
            this.txtApiUrl.Name = "txtApiUrl";
            this.txtApiUrl.Size = new System.Drawing.Size(367, 25);
            this.txtApiUrl.TabIndex = 2;
            this.txtApiUrl.Text = "https://api.hunyuan.cloud.tencent.com/v1";
            // 
            // lblApiUrl
            // 
            this.lblApiUrl.AutoSize = true;
            this.lblApiUrl.Location = new System.Drawing.Point(10, 15);
            this.lblApiUrl.Name = "lblApiUrl";
            this.lblApiUrl.Size = new System.Drawing.Size(69, 15);
            this.lblApiUrl.TabIndex = 0;
            this.lblApiUrl.Text = "API地址:";
            // 
            // txtApiKey
            // 
            this.txtApiKey.Location = new System.Drawing.Point(97, 45);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.PasswordChar = '*';
            this.txtApiKey.Size = new System.Drawing.Size(367, 25);
            this.txtApiKey.TabIndex = 8;
            // 
            // lblApiKey
            // 
            this.lblApiKey.AutoSize = true;
            this.lblApiKey.Location = new System.Drawing.Point(10, 48);
            this.lblApiKey.Name = "lblApiKey";
            this.lblApiKey.Size = new System.Drawing.Size(71, 15);
            this.lblApiKey.TabIndex = 7;
            this.lblApiKey.Text = "API Key:";
            // 
            // loadingSpinner
            // 
            this.loadingSpinner.Location = new System.Drawing.Point(35, 237);
            this.loadingSpinner.Name = "loadingSpinner";
            this.loadingSpinner.Size = new System.Drawing.Size(24, 24);
            this.loadingSpinner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.loadingSpinner.TabIndex = 7;
            this.loadingSpinner.TabStop = false;
            this.loadingSpinner.Visible = false;
            // 
            // middlePanel
            // 
            this.middlePanel.Controls.Add(this.label2);
            this.middlePanel.Controls.Add(this.label1);
            this.middlePanel.Controls.Add(this.tableLayoutPanel1);
            this.middlePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.middlePanel.Location = new System.Drawing.Point(0, 80);
            this.middlePanel.Name = "middlePanel";
            this.middlePanel.Padding = new System.Windows.Forms.Padding(10);
            this.middlePanel.Size = new System.Drawing.Size(1182, 673);
            this.middlePanel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.txtTarget, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtSource, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 30);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1157, 631);
            this.tableLayoutPanel1.TabIndex = 9;
            // 
            // txtTarget
            // 
            this.txtTarget.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTarget.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTarget.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtTarget.Location = new System.Drawing.Point(631, 3);
            this.txtTarget.Name = "txtTarget";
            this.txtTarget.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.txtTarget.Size = new System.Drawing.Size(523, 625);
            this.txtTarget.TabIndex = 8;
            this.txtTarget.Text = "";
            this.txtTarget.TextChanged += new System.EventHandler(this.txtTarget_TextChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnTranslateToChinese);
            this.panel1.Controls.Add(this.loadingSpinner);
            this.panel1.Controls.Add(this.btnTranslateToEnglish);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(531, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(94, 625);
            this.panel1.TabIndex = 0;
            // 
            // btnTranslateToChinese
            // 
            this.btnTranslateToChinese.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnTranslateToChinese.Enabled = false;
            this.btnTranslateToChinese.FlatAppearance.BorderSize = 0;
            this.btnTranslateToChinese.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTranslateToChinese.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTranslateToChinese.ForeColor = System.Drawing.Color.White;
            this.btnTranslateToChinese.Location = new System.Drawing.Point(7, 47);
            this.btnTranslateToChinese.Name = "btnTranslateToChinese";
            this.btnTranslateToChinese.Size = new System.Drawing.Size(80, 58);
            this.btnTranslateToChinese.TabIndex = 2;
            this.btnTranslateToChinese.Text = "译中 →";
            this.btnTranslateToChinese.UseVisualStyleBackColor = false;
            this.btnTranslateToChinese.Click += new System.EventHandler(this.btnTranslateToChinese_Click);
            // 
            // btnTranslateToEnglish
            // 
            this.btnTranslateToEnglish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnTranslateToEnglish.Enabled = false;
            this.btnTranslateToEnglish.FlatAppearance.BorderSize = 0;
            this.btnTranslateToEnglish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTranslateToEnglish.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTranslateToEnglish.ForeColor = System.Drawing.Color.White;
            this.btnTranslateToEnglish.Location = new System.Drawing.Point(7, 143);
            this.btnTranslateToEnglish.Name = "btnTranslateToEnglish";
            this.btnTranslateToEnglish.Size = new System.Drawing.Size(80, 58);
            this.btnTranslateToEnglish.TabIndex = 3;
            this.btnTranslateToEnglish.Text = "← 译英";
            this.btnTranslateToEnglish.UseVisualStyleBackColor = false;
            this.btnTranslateToEnglish.Click += new System.EventHandler(this.btnTranslateToEnglish_Click);
            // 
            // txtSource
            // 
            this.txtSource.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSource.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtSource.Location = new System.Drawing.Point(3, 3);
            this.txtSource.Name = "txtSource";
            this.txtSource.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedVertical;
            this.txtSource.Size = new System.Drawing.Size(522, 625);
            this.txtSource.TabIndex = 0;
            this.txtSource.Text = "";
            this.txtSource.TextChanged += new System.EventHandler(this.txtSource_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "English";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(640, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "Chinese";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 753);
            this.Controls.Add(this.middlePanel);
            this.Controls.Add(this.topPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "柠檬翻译助手";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loadingSpinner)).EndInit();
            this.middlePanel.ResumeLayout(false);
            this.middlePanel.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.PictureBox loadingSpinner;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtApiUrl;
        private System.Windows.Forms.Label lblApiUrl;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Label lblApiKey;
        private System.Windows.Forms.Panel middlePanel;
        private System.Windows.Forms.Button btnTranslateToChinese;
        private System.Windows.Forms.Button btnTranslateToEnglish;
        private System.Windows.Forms.RichTextBox txtSource;
        private System.Windows.Forms.RichTextBox txtTarget;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}
