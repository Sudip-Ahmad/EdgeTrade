namespace EdgeTrade.UserControls
{
    partial class AnalyticsView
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCross = new System.Windows.Forms.Panel();
            this.gridCross = new System.Windows.Forms.DataGridView();
            this.lblCrossTitle = new System.Windows.Forms.Label();
            this.pnlConverter = new System.Windows.Forms.Panel();
            this.lblConvTitle = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblTo = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblConvRate = new System.Windows.Forms.Label();
            this.pnlTrend = new System.Windows.Forms.Panel();
            this.pnlChartHost = new System.Windows.Forms.Panel();
            this.pnlTrendTop = new System.Windows.Forms.Panel();
            this.lblTrendTitle = new System.Windows.Forms.Label();
            this.cmbTrendCurrency = new System.Windows.Forms.ComboBox();
            this.pnlTop.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlCross.SuspendLayout();
            this.pnlConverter.SuspendLayout();
            this.pnlTrend.SuspendLayout();
            this.pnlChartHost.SuspendLayout();
            this.pnlTrendTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCross)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblStatus);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(1240, 52);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 12);
            this.lblTitle.Text = "Analytics";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 1;
            //
            // lblStatus
            //
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblStatus.Location = new System.Drawing.Point(140, 18);
            this.lblStatus.Size = new System.Drawing.Size(600, 18);
            this.lblStatus.Text = "Priced in BDT";
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 2;
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(1110, 10);
            this.btnRefresh.Size = new System.Drawing.Size(126, 32);
            this.btnRefresh.Text = "Refresh API";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 3;
            //
            // tlpMain
            //
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpMain.Controls.Add(this.pnlCross, 0, 0);
            this.tlpMain.SetColumnSpan(this.pnlCross, 2);
            this.tlpMain.Controls.Add(this.pnlConverter, 0, 1);
            this.tlpMain.Controls.Add(this.pnlTrend, 1, 1);
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.RowCount = 2;
            this.tlpMain.Size = new System.Drawing.Size(1240, 588);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.TabIndex = 4;
            //
            // pnlCross
            //
            this.pnlCross.Controls.Add(this.gridCross);
            this.pnlCross.Controls.Add(this.lblCrossTitle);
            this.pnlCross.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlCross.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCross.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.pnlCross.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCross.Name = "pnlCross";
            this.pnlCross.TabIndex = 5;
            //
            // gridCross
            //
            this.gridCross.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCross.Name = "gridCross";
            this.gridCross.TabIndex = 6;
            //
            // lblCrossTitle
            //
            this.lblCrossTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCrossTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblCrossTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(213)))), ((int)(((byte)(53)))));
            this.lblCrossTitle.Size = new System.Drawing.Size(1200, 28);
            this.lblCrossTitle.Text = "Live cross rates vs. P2P market";
            this.lblCrossTitle.Name = "lblCrossTitle";
            this.lblCrossTitle.TabIndex = 7;
            //
            // pnlConverter
            //
            this.pnlConverter.Controls.Add(this.lblConvTitle);
            this.pnlConverter.Controls.Add(this.lblAmount);
            this.pnlConverter.Controls.Add(this.txtAmount);
            this.pnlConverter.Controls.Add(this.lblFrom);
            this.pnlConverter.Controls.Add(this.cmbFrom);
            this.pnlConverter.Controls.Add(this.btnSwap);
            this.pnlConverter.Controls.Add(this.lblTo);
            this.pnlConverter.Controls.Add(this.cmbTo);
            this.pnlConverter.Controls.Add(this.lblResult);
            this.pnlConverter.Controls.Add(this.lblConvRate);
            this.pnlConverter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlConverter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConverter.Margin = new System.Windows.Forms.Padding(0, 6, 6, 0);
            this.pnlConverter.Padding = new System.Windows.Forms.Padding(10);
            this.pnlConverter.Name = "pnlConverter";
            this.pnlConverter.TabIndex = 8;
            //
            // lblConvTitle
            //
            this.lblConvTitle.AutoSize = true;
            this.lblConvTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblConvTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(213)))), ((int)(((byte)(53)))));
            this.lblConvTitle.Location = new System.Drawing.Point(12, 10);
            this.lblConvTitle.Text = "Currency converter";
            this.lblConvTitle.Name = "lblConvTitle";
            this.lblConvTitle.TabIndex = 9;
            //
            // lblAmount
            //
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblAmount.Location = new System.Drawing.Point(14, 46);
            this.lblAmount.Text = "Amount";
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.TabIndex = 10;
            //
            // txtAmount
            //
            this.txtAmount.Location = new System.Drawing.Point(14, 64);
            this.txtAmount.Size = new System.Drawing.Size(150, 25);
            this.txtAmount.Text = "100";
            this.txtAmount.TextChanged += new System.EventHandler(this.Converter_Changed);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.TabIndex = 11;
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblFrom.Location = new System.Drawing.Point(176, 46);
            this.lblFrom.Text = "From";
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.TabIndex = 12;
            //
            // cmbFrom
            //
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.Location = new System.Drawing.Point(176, 64);
            this.cmbFrom.Size = new System.Drawing.Size(90, 25);
            this.cmbFrom.SelectedIndexChanged += new System.EventHandler(this.Converter_Changed);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.TabIndex = 13;
            //
            // btnSwap
            //
            this.btnSwap.Location = new System.Drawing.Point(272, 62);
            this.btnSwap.Size = new System.Drawing.Size(40, 27);
            this.btnSwap.Text = "⇄";
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.TabIndex = 14;
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblTo.Location = new System.Drawing.Point(318, 46);
            this.lblTo.Text = "To";
            this.lblTo.Name = "lblTo";
            this.lblTo.TabIndex = 15;
            //
            // cmbTo
            //
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.Location = new System.Drawing.Point(318, 64);
            this.cmbTo.Size = new System.Drawing.Size(90, 25);
            this.cmbTo.SelectedIndexChanged += new System.EventHandler(this.Converter_Changed);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.TabIndex = 16;
            //
            // lblResult
            //
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblResult.Location = new System.Drawing.Point(12, 108);
            this.lblResult.Size = new System.Drawing.Size(460, 34);
            this.lblResult.Text = "—";
            this.lblResult.Name = "lblResult";
            this.lblResult.TabIndex = 17;
            //
            // lblConvRate
            //
            this.lblConvRate.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblConvRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblConvRate.Location = new System.Drawing.Point(14, 146);
            this.lblConvRate.Size = new System.Drawing.Size(460, 36);
            this.lblConvRate.Name = "lblConvRate";
            this.lblConvRate.TabIndex = 18;
            //
            // pnlTrend
            //
            this.pnlTrend.Controls.Add(this.pnlChartHost);
            this.pnlTrend.Controls.Add(this.pnlTrendTop);
            this.pnlTrend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTrend.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.pnlTrend.Padding = new System.Windows.Forms.Padding(10);
            this.pnlTrend.Name = "pnlTrend";
            this.pnlTrend.TabIndex = 19;
            //
            // pnlChartHost
            //
            this.pnlChartHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartHost.Name = "pnlChartHost";
            this.pnlChartHost.TabIndex = 20;
            //
            // pnlTrendTop
            //
            this.pnlTrendTop.Controls.Add(this.lblTrendTitle);
            this.pnlTrendTop.Controls.Add(this.cmbTrendCurrency);
            this.pnlTrendTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTrendTop.Size = new System.Drawing.Size(700, 36);
            this.pnlTrendTop.Name = "pnlTrendTop";
            this.pnlTrendTop.TabIndex = 21;
            //
            // lblTrendTitle
            //
            this.lblTrendTitle.AutoSize = true;
            this.lblTrendTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblTrendTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(213)))), ((int)(((byte)(53)))));
            this.lblTrendTitle.Location = new System.Drawing.Point(2, 4);
            this.lblTrendTitle.Text = "7-day trend";
            this.lblTrendTitle.Name = "lblTrendTitle";
            this.lblTrendTitle.TabIndex = 22;
            //
            // cmbTrendCurrency
            //
            this.cmbTrendCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrendCurrency.Location = new System.Drawing.Point(120, 2);
            this.cmbTrendCurrency.Size = new System.Drawing.Size(90, 25);
            this.cmbTrendCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbTrendCurrency_SelectedIndexChanged);
            this.cmbTrendCurrency.Name = "cmbTrendCurrency";
            this.cmbTrendCurrency.TabIndex = 23;
            //
            // AnalyticsView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(14)))), ((int)(((byte)(17)))));
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.pnlTop);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.Name = "AnalyticsView";
            this.Size = new System.Drawing.Size(1240, 640);
            ((System.ComponentModel.ISupportInitialize)(this.gridCross)).EndInit();
            this.pnlTrendTop.ResumeLayout(false);
            this.pnlTrendTop.PerformLayout();
            this.pnlChartHost.ResumeLayout(false);
            this.pnlChartHost.PerformLayout();
            this.pnlTrend.ResumeLayout(false);
            this.pnlTrend.PerformLayout();
            this.pnlConverter.ResumeLayout(false);
            this.pnlConverter.PerformLayout();
            this.pnlCross.ResumeLayout(false);
            this.pnlCross.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.tlpMain.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlCross;
        private System.Windows.Forms.DataGridView gridCross;
        private System.Windows.Forms.Label lblCrossTitle;
        private System.Windows.Forms.Panel pnlConverter;
        private System.Windows.Forms.Label lblConvTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblConvRate;
        private System.Windows.Forms.Panel pnlTrend;
        private System.Windows.Forms.Panel pnlChartHost;
        private System.Windows.Forms.Panel pnlTrendTop;
        private System.Windows.Forms.Label lblTrendTitle;
        private System.Windows.Forms.ComboBox cmbTrendCurrency;
    }
}
