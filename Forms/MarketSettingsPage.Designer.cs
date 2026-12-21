namespace EdgeTrade.Forms
{
    partial class MarketSettingsPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new EdgeTrade.Controls.GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlSettings = new System.Windows.Forms.Panel();
            this.lblSettingsTitle = new System.Windows.Forms.Label();
            this.lblPriceBand = new System.Windows.Forms.Label();
            this.txtPriceBand = new System.Windows.Forms.TextBox();
            this.lblPriceBandHelp = new System.Windows.Forms.Label();
            this.lblFee = new System.Windows.Forms.Label();
            this.txtFee = new System.Windows.Forms.TextBox();
            this.lblFeeHelp = new System.Windows.Forms.Label();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.pnlRates = new System.Windows.Forms.Panel();
            this.lblRatesTitle = new System.Windows.Forms.Label();
            this.lblRatesStatus = new System.Windows.Forms.Label();
            this.dgvRates = new EdgeTrade.Controls.ThemedGrid();
            this.colRateCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRateName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRateValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRefreshRates = new System.Windows.Forms.Button();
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
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Format = "N4";
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.pnlHeader.SuspendLayout();
            this.pnlSettings.SuspendLayout();
            this.pnlRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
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
            this.lblTitle.Text = "Market settings";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "The price band and the platform fee apply to every new ad and trade straight away.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // pnlSettings
            // 
            this.pnlSettings.Controls.Add(this.lblSettingsTitle);
            this.pnlSettings.Controls.Add(this.lblPriceBand);
            this.pnlSettings.Controls.Add(this.txtPriceBand);
            this.pnlSettings.Controls.Add(this.lblPriceBandHelp);
            this.pnlSettings.Controls.Add(this.lblFee);
            this.pnlSettings.Controls.Add(this.txtFee);
            this.pnlSettings.Controls.Add(this.lblFeeHelp);
            this.pnlSettings.Controls.Add(this.btnSaveSettings);
            this.pnlSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlSettings.Location = new System.Drawing.Point(0, 100);
            this.pnlSettings.Size = new System.Drawing.Size(488, 330);
            this.pnlSettings.Name = "pnlSettings";
            // 
            // lblSettingsTitle
            // 
            this.lblSettingsTitle.AutoSize = true;
            this.lblSettingsTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSettingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblSettingsTitle.Location = new System.Drawing.Point(20, 16);
            this.lblSettingsTitle.Text = "Price band and fee";
            this.lblSettingsTitle.Name = "lblSettingsTitle";
            // 
            // lblPriceBand
            // 
            this.lblPriceBand.AutoSize = true;
            this.lblPriceBand.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceBand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblPriceBand.Location = new System.Drawing.Point(20, 56);
            this.lblPriceBand.Text = "Price band (± % from the live rate)";
            this.lblPriceBand.Name = "lblPriceBand";
            // 
            // txtPriceBand
            // 
            this.txtPriceBand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtPriceBand.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPriceBand.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPriceBand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtPriceBand.Location = new System.Drawing.Point(20, 78);
            this.txtPriceBand.Size = new System.Drawing.Size(160, 27);
            this.txtPriceBand.TabIndex = 0;
            this.txtPriceBand.Name = "txtPriceBand";
            // 
            // lblPriceBandHelp
            // 
            this.lblPriceBandHelp.AutoSize = true;
            this.lblPriceBandHelp.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriceBandHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblPriceBandHelp.Location = new System.Drawing.Point(20, 110);
            this.lblPriceBandHelp.Text = "Ads must be priced within this % of the live rate. Default 5.";
            this.lblPriceBandHelp.Name = "lblPriceBandHelp";
            // 
            // lblFee
            // 
            this.lblFee.AutoSize = true;
            this.lblFee.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblFee.Location = new System.Drawing.Point(20, 146);
            this.lblFee.Text = "Platform fee (%)";
            this.lblFee.Name = "lblFee";
            // 
            // txtFee
            // 
            this.txtFee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtFee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFee.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtFee.Location = new System.Drawing.Point(20, 168);
            this.txtFee.Size = new System.Drawing.Size(160, 27);
            this.txtFee.TabIndex = 1;
            this.txtFee.Name = "txtFee";
            // 
            // lblFeeHelp
            // 
            this.lblFeeHelp.AutoSize = true;
            this.lblFeeHelp.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeeHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblFeeHelp.Location = new System.Drawing.Point(20, 200);
            this.lblFeeHelp.Text = "Taken from the seller when an admin approves a trade. Default 0.50.";
            this.lblFeeHelp.Name = "lblFeeHelp";
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btnSaveSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveSettings.FlatAppearance.BorderSize = 0;
            this.btnSaveSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnSaveSettings.Location = new System.Drawing.Point(20, 252);
            this.btnSaveSettings.Size = new System.Drawing.Size(180, 40);
            this.btnSaveSettings.TabIndex = 2;
            this.btnSaveSettings.Text = "Save settings";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // pnlRates
            // 
            this.pnlRates.Controls.Add(this.lblRatesTitle);
            this.pnlRates.Controls.Add(this.lblRatesStatus);
            this.pnlRates.Controls.Add(this.dgvRates);
            this.pnlRates.Controls.Add(this.btnRefreshRates);
            this.pnlRates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlRates.Location = new System.Drawing.Point(504, 100);
            this.pnlRates.Size = new System.Drawing.Size(488, 470);
            this.pnlRates.Name = "pnlRates";
            // 
            // lblRatesTitle
            // 
            this.lblRatesTitle.AutoSize = true;
            this.lblRatesTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblRatesTitle.Location = new System.Drawing.Point(20, 16);
            this.lblRatesTitle.Text = "Live rates (BDT)";
            this.lblRatesTitle.Name = "lblRatesTitle";
            // 
            // lblRatesStatus
            // 
            this.lblRatesStatus.AutoSize = true;
            this.lblRatesStatus.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblRatesStatus.Location = new System.Drawing.Point(20, 44);
            this.lblRatesStatus.Text = "Loading...";
            this.lblRatesStatus.Name = "lblRatesStatus";
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left));
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRates.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRates.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRates.ColumnHeadersHeight = 32;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colRateCode,
                this.colRateName,
                this.colRateValue});
            this.dgvRates.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvRates.Location = new System.Drawing.Point(20, 76);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowTemplate.Height = 30;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(448, 316);
            this.dgvRates.TabIndex = 3;
            this.dgvRates.Name = "dgvRates";
            // 
            // colRateCode
            // 
            this.colRateCode.DataPropertyName = "CurrencyCode";
            this.colRateCode.FillWeight = 60F;
            this.colRateCode.HeaderText = "CURRENCY";
            this.colRateCode.Name = "colRateCode";
            this.colRateCode.ReadOnly = true;
            // 
            // colRateName
            // 
            this.colRateName.DataPropertyName = "CurrencyName";
            this.colRateName.FillWeight = 130F;
            this.colRateName.HeaderText = "NAME";
            this.colRateName.Name = "colRateName";
            this.colRateName.ReadOnly = true;
            // 
            // colRateValue
            // 
            this.colRateValue.DataPropertyName = "RateToBdt";
            this.colRateValue.DefaultCellStyle = dataGridViewCellStyle3;
            this.colRateValue.FillWeight = 90F;
            this.colRateValue.HeaderText = "1 UNIT IN BDT";
            this.colRateValue.Name = "colRateValue";
            this.colRateValue.ReadOnly = true;
            // 
            // btnRefreshRates
            // 
            this.btnRefreshRates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnRefreshRates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshRates.FlatAppearance.BorderSize = 0;
            this.btnRefreshRates.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnRefreshRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshRates.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshRates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnRefreshRates.Location = new System.Drawing.Point(20, 408);
            this.btnRefreshRates.Size = new System.Drawing.Size(180, 40);
            this.btnRefreshRates.TabIndex = 4;
            this.btnRefreshRates.Text = "Refresh from API";
            this.btnRefreshRates.UseVisualStyleBackColor = false;
            this.btnRefreshRates.Name = "btnRefreshRates";
            this.btnRefreshRates.Click += new System.EventHandler(this.btnRefreshRates_Click);
            // 
            // MarketSettingsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSettings);
            this.Controls.Add(this.pnlRates);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "MarketSettingsPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.MarketSettingsPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSettings.ResumeLayout(false);
            this.pnlSettings.PerformLayout();
            this.pnlRates.ResumeLayout(false);
            this.pnlRates.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlSettings;
        private System.Windows.Forms.Label lblSettingsTitle;
        private System.Windows.Forms.Label lblPriceBand;
        private System.Windows.Forms.TextBox txtPriceBand;
        private System.Windows.Forms.Label lblPriceBandHelp;
        private System.Windows.Forms.Label lblFee;
        private System.Windows.Forms.TextBox txtFee;
        private System.Windows.Forms.Label lblFeeHelp;
        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.Panel pnlRates;
        private System.Windows.Forms.Label lblRatesTitle;
        private System.Windows.Forms.Label lblRatesStatus;
        private EdgeTrade.Controls.ThemedGrid dgvRates;
        private System.Windows.Forms.Button btnRefreshRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateValue;
    }
}
