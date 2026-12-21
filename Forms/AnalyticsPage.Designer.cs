namespace EdgeTrade.Forms
{
    partial class AnalyticsPage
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new EdgeTrade.Controls.GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.cboChartCurrency = new System.Windows.Forms.ComboBox();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.btn7Days = new System.Windows.Forms.Button();
            this.btn30Days = new System.Windows.Forms.Button();
            this.chartRates = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlConverter = new System.Windows.Forms.Panel();
            this.lblConverterTitle = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cboFrom = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblTo = new System.Windows.Forms.Label();
            this.cboTo = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblRateLine = new System.Windows.Forms.Label();
            this.pnlMatrix = new System.Windows.Forms.Panel();
            this.lblMatrixTitle = new System.Windows.Forms.Label();
            this.lblMatrixLive = new System.Windows.Forms.Label();
            this.dgvMatrix = new EdgeTrade.Controls.ThemedGrid();
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.pnlHeader.SuspendLayout();
            this.pnlChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).BeginInit();
            this.pnlConverter.SuspendLayout();
            this.pnlMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlHeader.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(9)))), ((int)(((byte)(74)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(992, 84);
            this.pnlHeader.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Text = "Market analytics";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "Live cross rates and how each currency has moved, priced in your pricing currency.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // pnlChart
            // 
            this.pnlChart.Controls.Add(this.lblChartTitle);
            this.pnlChart.Controls.Add(this.cboChartCurrency);
            this.pnlChart.Controls.Add(this.lblStats);
            this.pnlChart.Controls.Add(this.lblChange);
            this.pnlChart.Controls.Add(this.btn7Days);
            this.pnlChart.Controls.Add(this.btn30Days);
            this.pnlChart.Controls.Add(this.chartRates);
            this.pnlChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlChart.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlChart.Location = new System.Drawing.Point(0, 100);
            this.pnlChart.Size = new System.Drawing.Size(992, 400);
            this.pnlChart.Name = "pnlChart";
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblChartTitle.Location = new System.Drawing.Point(20, 16);
            this.lblChartTitle.Text = "USD / BDT";
            this.lblChartTitle.Name = "lblChartTitle";
            // 
            // cboChartCurrency
            // 
            this.cboChartCurrency.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.cboChartCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboChartCurrency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboChartCurrency.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboChartCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboChartCurrency.FormattingEnabled = true;
            this.cboChartCurrency.Location = new System.Drawing.Point(20, 50);
            this.cboChartCurrency.Size = new System.Drawing.Size(150, 27);
            this.cboChartCurrency.TabIndex = 0;
            this.cboChartCurrency.Name = "cboChartCurrency";
            this.cboChartCurrency.SelectedIndexChanged += new System.EventHandler(this.cboChartCurrency_SelectedIndexChanged);
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.lblStats.Location = new System.Drawing.Point(186, 54);
            this.lblStats.Text = "Now  High  Low";
            this.lblStats.Name = "lblStats";
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.lblChange.Location = new System.Drawing.Point(520, 54);
            this.lblChange.Text = "0.00%";
            this.lblChange.Name = "lblChange";
            // 
            // btn7Days
            // 
            this.btn7Days.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btn7Days.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btn7Days.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn7Days.FlatAppearance.BorderSize = 0;
            this.btn7Days.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btn7Days.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7Days.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn7Days.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btn7Days.Location = new System.Drawing.Point(824, 48);
            this.btn7Days.Size = new System.Drawing.Size(72, 32);
            this.btn7Days.TabIndex = 1;
            this.btn7Days.Text = "7D";
            this.btn7Days.UseVisualStyleBackColor = false;
            this.btn7Days.Name = "btn7Days";
            this.btn7Days.Click += new System.EventHandler(this.btn7Days_Click);
            // 
            // btn30Days
            // 
            this.btn30Days.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btn30Days.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.btn30Days.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn30Days.FlatAppearance.BorderSize = 0;
            this.btn30Days.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btn30Days.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn30Days.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn30Days.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btn30Days.Location = new System.Drawing.Point(900, 48);
            this.btn30Days.Size = new System.Drawing.Size(72, 32);
            this.btn30Days.TabIndex = 2;
            this.btn30Days.Text = "30D";
            this.btn30Days.UseVisualStyleBackColor = false;
            this.btn30Days.Name = "btn30Days";
            this.btn30Days.Click += new System.EventHandler(this.btn30Days_Click);
            // 
            // chartRates
            // 
            this.chartRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.chartRates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            chartArea1.AxisX.LabelStyle.Format = "dd MMM";
            chartArea1.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            chartArea1.AxisX.MajorTickMark.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            chartArea1.AxisY.LabelStyle.Format = "N2";
            chartArea1.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.AxisX.IsMarginVisible = false;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea1.BackColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.chartRates.ChartAreas.Add(chartArea1);
            this.chartRates.Location = new System.Drawing.Point(8, 94);
            this.chartRates.Name = "chartRates";
            series1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
            series1.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Area;
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            series1.Name = "Area";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.BorderWidth = 3;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            series2.MarkerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            series2.MarkerBorderWidth = 2;
            series2.MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            series2.MarkerSize = 9;
            series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series2.Name = "Line";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            this.chartRates.Series.Add(series1);
            this.chartRates.Series.Add(series2);
            this.chartRates.Size = new System.Drawing.Size(976, 296);
            this.chartRates.TabIndex = 3;
            this.chartRates.TabStop = false;
            // 
            // pnlConverter
            // 
            this.pnlConverter.Controls.Add(this.lblConverterTitle);
            this.pnlConverter.Controls.Add(this.lblAmount);
            this.pnlConverter.Controls.Add(this.txtAmount);
            this.pnlConverter.Controls.Add(this.lblFrom);
            this.pnlConverter.Controls.Add(this.cboFrom);
            this.pnlConverter.Controls.Add(this.btnSwap);
            this.pnlConverter.Controls.Add(this.lblTo);
            this.pnlConverter.Controls.Add(this.cboTo);
            this.pnlConverter.Controls.Add(this.lblResult);
            this.pnlConverter.Controls.Add(this.lblRateLine);
            this.pnlConverter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlConverter.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlConverter.Location = new System.Drawing.Point(0, 516);
            this.pnlConverter.Size = new System.Drawing.Size(992, 150);
            this.pnlConverter.Name = "pnlConverter";
            // 
            // lblConverterTitle
            // 
            this.lblConverterTitle.AutoSize = true;
            this.lblConverterTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConverterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblConverterTitle.Location = new System.Drawing.Point(20, 16);
            this.lblConverterTitle.Text = "Currency converter";
            this.lblConverterTitle.Name = "lblConverterTitle";
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblAmount.Location = new System.Drawing.Point(20, 50);
            this.lblAmount.Text = "Amount";
            this.lblAmount.Name = "lblAmount";
            // 
            // txtAmount
            // 
            this.txtAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtAmount.Location = new System.Drawing.Point(20, 72);
            this.txtAmount.Size = new System.Drawing.Size(190, 27);
            this.txtAmount.TabIndex = 4;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblFrom.Location = new System.Drawing.Point(230, 50);
            this.lblFrom.Text = "From";
            this.lblFrom.Name = "lblFrom";
            // 
            // cboFrom
            // 
            this.cboFrom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.cboFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFrom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFrom.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboFrom.FormattingEnabled = true;
            this.cboFrom.Location = new System.Drawing.Point(230, 72);
            this.cboFrom.Size = new System.Drawing.Size(130, 27);
            this.cboFrom.TabIndex = 5;
            this.cboFrom.Name = "cboFrom";
            this.cboFrom.SelectedIndexChanged += new System.EventHandler(this.cboFrom_SelectedIndexChanged);
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnSwap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSwap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnSwap.Location = new System.Drawing.Point(370, 71);
            this.btnSwap.Size = new System.Drawing.Size(40, 29);
            this.btnSwap.TabIndex = 6;
            this.btnSwap.Text = "⇄";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTo.Location = new System.Drawing.Point(420, 50);
            this.lblTo.Text = "To";
            this.lblTo.Name = "lblTo";
            // 
            // cboTo
            // 
            this.cboTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.cboTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboTo.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboTo.FormattingEnabled = true;
            this.cboTo.Location = new System.Drawing.Point(420, 72);
            this.cboTo.Size = new System.Drawing.Size(130, 27);
            this.cboTo.TabIndex = 7;
            this.cboTo.Name = "cboTo";
            this.cboTo.SelectedIndexChanged += new System.EventHandler(this.cboTo_SelectedIndexChanged);
            // 
            // lblResult
            // 
            this.lblResult.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblResult.Font = new System.Drawing.Font("Bahnschrift SemiBold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblResult.Location = new System.Drawing.Point(580, 62);
            this.lblResult.Size = new System.Drawing.Size(392, 44);
            this.lblResult.Text = "0.00";
            this.lblResult.Name = "lblResult";
            // 
            // lblRateLine
            // 
            this.lblRateLine.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblRateLine.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRateLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblRateLine.Location = new System.Drawing.Point(20, 110);
            this.lblRateLine.Size = new System.Drawing.Size(952, 24);
            this.lblRateLine.Text = "";
            this.lblRateLine.Name = "lblRateLine";
            // 
            // pnlMatrix
            // 
            this.pnlMatrix.Controls.Add(this.lblMatrixTitle);
            this.pnlMatrix.Controls.Add(this.lblMatrixLive);
            this.pnlMatrix.Controls.Add(this.dgvMatrix);
            this.pnlMatrix.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlMatrix.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlMatrix.Location = new System.Drawing.Point(0, 682);
            this.pnlMatrix.Size = new System.Drawing.Size(992, 352);
            this.pnlMatrix.Name = "pnlMatrix";
            // 
            // lblMatrixTitle
            // 
            this.lblMatrixTitle.AutoSize = true;
            this.lblMatrixTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatrixTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblMatrixTitle.Location = new System.Drawing.Point(20, 16);
            this.lblMatrixTitle.Text = "Cross-rate matrix  ·  1 row unit = ? column unit";
            this.lblMatrixTitle.Name = "lblMatrixTitle";
            // 
            // lblMatrixLive
            // 
            this.lblMatrixLive.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblMatrixLive.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatrixLive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.lblMatrixLive.Location = new System.Drawing.Point(912, 19);
            this.lblMatrixLive.Size = new System.Drawing.Size(60, 18);
            this.lblMatrixLive.Text = "LIVE";
            this.lblMatrixLive.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblMatrixLive.Name = "lblMatrixLive";
            // 
            // dgvMatrix
            // 
            this.dgvMatrix.AllowUserToAddRows = false;
            this.dgvMatrix.AllowUserToDeleteRows = false;
            this.dgvMatrix.AllowUserToResizeRows = false;
            this.dgvMatrix.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvMatrix.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMatrix.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvMatrix.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMatrix.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvMatrix.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvMatrix.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMatrix.ColumnHeadersHeight = 36;
            this.dgvMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMatrix.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
});
            this.dgvMatrix.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvMatrix.EnableHeadersVisualStyles = false;
            this.dgvMatrix.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvMatrix.Location = new System.Drawing.Point(12, 50);
            this.dgvMatrix.MultiSelect = false;
            this.dgvMatrix.ReadOnly = true;
            this.dgvMatrix.RowHeadersVisible = false;
            this.dgvMatrix.RowTemplate.Height = 31;
            this.dgvMatrix.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMatrix.Size = new System.Drawing.Size(968, 290);
            this.dgvMatrix.TabIndex = 8;
            this.dgvMatrix.Name = "dgvMatrix";
            this.dgvMatrix.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMatrix_CellFormatting);
            // 
            // AnalyticsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlChart);
            this.Controls.Add(this.pnlConverter);
            this.Controls.Add(this.pnlMatrix);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.AutoScroll = true;
            this.Name = "AnalyticsPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.AnalyticsPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartRates)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMatrix)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlChart.ResumeLayout(false);
            this.pnlChart.PerformLayout();
            this.pnlConverter.ResumeLayout(false);
            this.pnlConverter.PerformLayout();
            this.pnlMatrix.ResumeLayout(false);
            this.pnlMatrix.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.ComboBox cboChartCurrency;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btn7Days;
        private System.Windows.Forms.Button btn30Days;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRates;
        private System.Windows.Forms.Panel pnlConverter;
        private System.Windows.Forms.Label lblConverterTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cboFrom;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.ComboBox cboTo;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblRateLine;
        private System.Windows.Forms.Panel pnlMatrix;
        private System.Windows.Forms.Label lblMatrixTitle;
        private System.Windows.Forms.Label lblMatrixLive;
        private EdgeTrade.Controls.ThemedGrid dgvMatrix;
    }
}
