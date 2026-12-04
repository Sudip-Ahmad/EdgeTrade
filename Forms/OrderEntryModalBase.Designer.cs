namespace EdgeTrade.Forms
{
    partial class OrderEntryModalBase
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
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSubheading = new System.Windows.Forms.Label();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.btnUseApiRate = new System.Windows.Forms.Button();
            this.lblMin = new System.Windows.Forms.Label();
            this.txtMin = new System.Windows.Forms.TextBox();
            this.lblMax = new System.Windows.Forms.Label();
            this.txtMax = new System.Windows.Forms.TextBox();
            this.lblBenchmark = new System.Windows.Forms.Label();
            this.lblRange = new System.Windows.Forms.Label();
            this.lblDeviation = new System.Windows.Forms.Label();
            this.lblEscrow = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblHeading
            //
            this.lblHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblHeading.Location = new System.Drawing.Point(24, 18);
            this.lblHeading.Size = new System.Drawing.Size(432, 30);
            this.lblHeading.Text = "Post Order";
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.TabIndex = 0;
            //
            // lblSubheading
            //
            this.lblSubheading.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubheading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblSubheading.Location = new System.Drawing.Point(26, 50);
            this.lblSubheading.Size = new System.Drawing.Size(430, 32);
            this.lblSubheading.Text = "Priced in your base currency.";
            this.lblSubheading.Name = "lblSubheading";
            this.lblSubheading.TabIndex = 1;
            //
            // lblCurrency
            //
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblCurrency.Location = new System.Drawing.Point(24, 92);
            this.lblCurrency.Size = new System.Drawing.Size(60, 13);
            this.lblCurrency.Text = "Currency";
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.TabIndex = 2;
            //
            // cmbCurrency
            //
            this.cmbCurrency.Location = new System.Drawing.Point(24, 110);
            this.cmbCurrency.Size = new System.Drawing.Size(432, 25);
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.TabIndex = 3;
            //
            // lblQuantity
            //
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblQuantity.Location = new System.Drawing.Point(24, 146);
            this.lblQuantity.Size = new System.Drawing.Size(60, 13);
            this.lblQuantity.Text = "Quantity";
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.TabIndex = 4;
            //
            // txtQuantity
            //
            this.txtQuantity.Location = new System.Drawing.Point(24, 164);
            this.txtQuantity.Size = new System.Drawing.Size(432, 25);
            this.txtQuantity.TextChanged += new System.EventHandler(this.Input_Changed);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.TabIndex = 5;
            //
            // lblRate
            //
            this.lblRate.AutoSize = true;
            this.lblRate.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblRate.Location = new System.Drawing.Point(24, 200);
            this.lblRate.Size = new System.Drawing.Size(60, 13);
            this.lblRate.Text = "Rate";
            this.lblRate.Name = "lblRate";
            this.lblRate.TabIndex = 6;
            //
            // txtRate
            //
            this.txtRate.Location = new System.Drawing.Point(24, 218);
            this.txtRate.Size = new System.Drawing.Size(316, 25);
            this.txtRate.TextChanged += new System.EventHandler(this.Input_Changed);
            this.txtRate.Name = "txtRate";
            this.txtRate.TabIndex = 7;
            //
            // btnUseApiRate
            //
            this.btnUseApiRate.Location = new System.Drawing.Point(346, 217);
            this.btnUseApiRate.Size = new System.Drawing.Size(110, 27);
            this.btnUseApiRate.Text = "Use API rate";
            this.btnUseApiRate.Click += new System.EventHandler(this.btnUseApiRate_Click);
            this.btnUseApiRate.Name = "btnUseApiRate";
            this.btnUseApiRate.TabIndex = 8;
            //
            // lblMin
            //
            this.lblMin.AutoSize = true;
            this.lblMin.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblMin.Location = new System.Drawing.Point(24, 254);
            this.lblMin.Size = new System.Drawing.Size(60, 13);
            this.lblMin.Text = "Min per trade (blank = 10%)";
            this.lblMin.Name = "lblMin";
            this.lblMin.TabIndex = 9;
            //
            // txtMin
            //
            this.txtMin.Location = new System.Drawing.Point(24, 272);
            this.txtMin.Size = new System.Drawing.Size(208, 25);
            this.txtMin.Name = "txtMin";
            this.txtMin.TabIndex = 10;
            //
            // lblMax
            //
            this.lblMax.AutoSize = true;
            this.lblMax.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblMax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblMax.Location = new System.Drawing.Point(248, 254);
            this.lblMax.Size = new System.Drawing.Size(60, 13);
            this.lblMax.Text = "Max per trade (blank = all)";
            this.lblMax.Name = "lblMax";
            this.lblMax.TabIndex = 11;
            //
            // txtMax
            //
            this.txtMax.Location = new System.Drawing.Point(248, 272);
            this.txtMax.Size = new System.Drawing.Size(208, 25);
            this.txtMax.Name = "txtMax";
            this.txtMax.TabIndex = 12;
            //
            // lblBenchmark
            //
            this.lblBenchmark.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBenchmark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblBenchmark.Location = new System.Drawing.Point(24, 312);
            this.lblBenchmark.Size = new System.Drawing.Size(432, 20);
            this.lblBenchmark.Name = "lblBenchmark";
            this.lblBenchmark.TabIndex = 13;
            //
            // lblRange
            //
            this.lblRange.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblRange.Location = new System.Drawing.Point(24, 334);
            this.lblRange.Size = new System.Drawing.Size(432, 20);
            this.lblRange.Name = "lblRange";
            this.lblRange.TabIndex = 14;
            //
            // lblDeviation
            //
            this.lblDeviation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDeviation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblDeviation.Location = new System.Drawing.Point(24, 356);
            this.lblDeviation.Size = new System.Drawing.Size(432, 20);
            this.lblDeviation.Name = "lblDeviation";
            this.lblDeviation.TabIndex = 15;
            //
            // lblEscrow
            //
            this.lblEscrow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEscrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblEscrow.Location = new System.Drawing.Point(24, 378);
            this.lblEscrow.Size = new System.Drawing.Size(432, 20);
            this.lblEscrow.Name = "lblEscrow";
            this.lblEscrow.TabIndex = 16;
            //
            // lblError
            //
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(70)))), ((int)(((byte)(93)))));
            this.lblError.Location = new System.Drawing.Point(24, 406);
            this.lblError.Size = new System.Drawing.Size(432, 48);
            this.lblError.Name = "lblError";
            this.lblError.TabIndex = 17;
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(24, 462);
            this.btnCancel.Size = new System.Drawing.Size(140, 38);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 18;
            //
            // btnSubmit
            //
            this.btnSubmit.Location = new System.Drawing.Point(176, 462);
            this.btnSubmit.Size = new System.Drawing.Size(280, 38);
            this.btnSubmit.Text = "Post Order";
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.TabIndex = 19;
            //
            // OrderEntryModalBase
            //
            this.AcceptButton = this.btnSubmit;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 522);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblEscrow);
            this.Controls.Add(this.lblDeviation);
            this.Controls.Add(this.lblRange);
            this.Controls.Add(this.lblBenchmark);
            this.Controls.Add(this.txtMax);
            this.Controls.Add(this.lblMax);
            this.Controls.Add(this.txtMin);
            this.Controls.Add(this.lblMin);
            this.Controls.Add(this.btnUseApiRate);
            this.Controls.Add(this.txtRate);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.lblSubheading);
            this.Controls.Add(this.lblHeading);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderEntryModalBase";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EdgeTrade — Post Order";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.Label lblHeading;
        protected System.Windows.Forms.Label lblSubheading;
        protected System.Windows.Forms.Label lblCurrency;
        protected System.Windows.Forms.ComboBox cmbCurrency;
        protected System.Windows.Forms.Label lblQuantity;
        protected System.Windows.Forms.TextBox txtQuantity;
        protected System.Windows.Forms.Label lblRate;
        protected System.Windows.Forms.TextBox txtRate;
        protected System.Windows.Forms.Button btnUseApiRate;
        protected System.Windows.Forms.Label lblMin;
        protected System.Windows.Forms.TextBox txtMin;
        protected System.Windows.Forms.Label lblMax;
        protected System.Windows.Forms.TextBox txtMax;
        protected System.Windows.Forms.Label lblBenchmark;
        protected System.Windows.Forms.Label lblRange;
        protected System.Windows.Forms.Label lblDeviation;
        protected System.Windows.Forms.Label lblEscrow;
        protected System.Windows.Forms.Label lblError;
        protected System.Windows.Forms.Button btnCancel;
        protected System.Windows.Forms.Button btnSubmit;
    }
}
