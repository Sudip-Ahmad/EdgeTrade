namespace EdgeTrade.UserControls
{
    partial class MarketplaceView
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
            this.lblPricedIn = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnPostBid = new System.Windows.Forms.Button();
            this.btnPostSell = new System.Windows.Forms.Button();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tlpBook = new System.Windows.Forms.TableLayoutPanel();
            this.pnlAsks = new System.Windows.Forms.Panel();
            this.gridAsks = new System.Windows.Forms.DataGridView();
            this.lblAsksBenchmark = new System.Windows.Forms.Label();
            this.lblAsksTitle = new System.Windows.Forms.Label();
            this.pnlBids = new System.Windows.Forms.Panel();
            this.gridBids = new System.Windows.Forms.DataGridView();
            this.lblBidsBenchmark = new System.Windows.Forms.Label();
            this.lblBidsTitle = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.tlpBook.SuspendLayout();
            this.pnlAsks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAsks)).BeginInit();
            this.pnlBids.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBids)).BeginInit();
            this.SuspendLayout();
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this.lblPricedIn);
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.btnPostBid);
            this.pnlTop.Controls.Add(this.btnPostSell);
            this.pnlTop.Controls.Add(this.cmbCurrency);
            this.pnlTop.Controls.Add(this.lblCurrency);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1240, 56);
            this.pnlTop.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(118, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Marketplace";
            //
            // lblCurrency
            //
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblCurrency.Location = new System.Drawing.Point(160, 19);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(54, 15);
            this.lblCurrency.TabIndex = 1;
            this.lblCurrency.Text = "Currency";
            //
            // cmbCurrency
            //
            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Location = new System.Drawing.Point(222, 15);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.Size = new System.Drawing.Size(140, 21);
            this.cmbCurrency.TabIndex = 2;
            this.cmbCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbCurrency_SelectedIndexChanged);
            //
            // btnPostSell
            //
            this.btnPostSell.Location = new System.Drawing.Point(380, 11);
            this.btnPostSell.Name = "btnPostSell";
            this.btnPostSell.Size = new System.Drawing.Size(140, 32);
            this.btnPostSell.TabIndex = 3;
            this.btnPostSell.Text = "+ Post Sell Offer";
            this.btnPostSell.Click += new System.EventHandler(this.btnPostSell_Click);
            //
            // btnPostBid
            //
            this.btnPostBid.Location = new System.Drawing.Point(528, 11);
            this.btnPostBid.Name = "btnPostBid";
            this.btnPostBid.Size = new System.Drawing.Size(140, 32);
            this.btnPostBid.TabIndex = 4;
            this.btnPostBid.Text = "+ Post Buy Bid";
            this.btnPostBid.Click += new System.EventHandler(this.btnPostBid_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(676, 11);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 32);
            this.btnRefresh.TabIndex = 5;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblPricedIn
            //
            this.lblPricedIn.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right))));
            this.lblPricedIn.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPricedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(142)))), ((int)(((byte)(156)))));
            this.lblPricedIn.Location = new System.Drawing.Point(780, 19);
            this.lblPricedIn.Name = "lblPricedIn";
            this.lblPricedIn.Size = new System.Drawing.Size(456, 18);
            this.lblPricedIn.TabIndex = 6;
            this.lblPricedIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // tlpBook
            //
            this.tlpBook.ColumnCount = 2;
            this.tlpBook.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBook.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBook.Controls.Add(this.pnlAsks, 0, 0);
            this.tlpBook.Controls.Add(this.pnlBids, 1, 0);
            this.tlpBook.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBook.Location = new System.Drawing.Point(0, 56);
            this.tlpBook.Name = "tlpBook";
            this.tlpBook.RowCount = 1;
            this.tlpBook.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBook.Size = new System.Drawing.Size(1240, 584);
            this.tlpBook.TabIndex = 1;
            //
            // pnlAsks
            //
            this.pnlAsks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlAsks.Controls.Add(this.gridAsks);
            this.pnlAsks.Controls.Add(this.lblAsksBenchmark);
            this.pnlAsks.Controls.Add(this.lblAsksTitle);
            this.pnlAsks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAsks.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlAsks.Name = "pnlAsks";
            this.pnlAsks.Padding = new System.Windows.Forms.Padding(10);
            this.pnlAsks.TabIndex = 0;
            //
            // lblAsksTitle
            //
            this.lblAsksTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAsksTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblAsksTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(203)))), ((int)(((byte)(129)))));
            this.lblAsksTitle.Name = "lblAsksTitle";
            this.lblAsksTitle.Size = new System.Drawing.Size(594, 26);
            this.lblAsksTitle.TabIndex = 0;
            this.lblAsksTitle.Text = "Seller Rates (Asks) — buy from these sellers";
            //
            // lblAsksBenchmark
            //
            this.lblAsksBenchmark.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAsksBenchmark.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAsksBenchmark.Name = "lblAsksBenchmark";
            this.lblAsksBenchmark.Size = new System.Drawing.Size(594, 36);
            this.lblAsksBenchmark.TabIndex = 1;
            this.lblAsksBenchmark.Text = "API benchmark";
            //
            // gridAsks
            //
            this.gridAsks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridAsks.Name = "gridAsks";
            this.gridAsks.TabIndex = 2;
            //
            // pnlBids
            //
            this.pnlBids.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlBids.Controls.Add(this.gridBids);
            this.pnlBids.Controls.Add(this.lblBidsBenchmark);
            this.pnlBids.Controls.Add(this.lblBidsTitle);
            this.pnlBids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBids.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlBids.Name = "pnlBids";
            this.pnlBids.Padding = new System.Windows.Forms.Padding(10);
            this.pnlBids.TabIndex = 1;
            //
            // lblBidsTitle
            //
            this.lblBidsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBidsTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblBidsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(70)))), ((int)(((byte)(93)))));
            this.lblBidsTitle.Name = "lblBidsTitle";
            this.lblBidsTitle.Size = new System.Drawing.Size(594, 26);
            this.lblBidsTitle.TabIndex = 0;
            this.lblBidsTitle.Text = "Buyer Rates (Bids) — sell to these buyers";
            //
            // lblBidsBenchmark
            //
            this.lblBidsBenchmark.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBidsBenchmark.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBidsBenchmark.Name = "lblBidsBenchmark";
            this.lblBidsBenchmark.Size = new System.Drawing.Size(594, 36);
            this.lblBidsBenchmark.TabIndex = 1;
            this.lblBidsBenchmark.Text = "API benchmark";
            //
            // gridBids
            //
            this.gridBids.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridBids.Name = "gridBids";
            this.gridBids.TabIndex = 2;
            //
            // MarketplaceView
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(14)))), ((int)(((byte)(17)))));
            this.Controls.Add(this.tlpBook);
            this.Controls.Add(this.pnlTop);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.Name = "MarketplaceView";
            this.Size = new System.Drawing.Size(1240, 640);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tlpBook.ResumeLayout(false);
            this.pnlAsks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridAsks)).EndInit();
            this.pnlBids.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridBids)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.Button btnPostSell;
        private System.Windows.Forms.Button btnPostBid;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblPricedIn;
        private System.Windows.Forms.TableLayoutPanel tlpBook;
        private System.Windows.Forms.Panel pnlAsks;
        private System.Windows.Forms.Label lblAsksTitle;
        private System.Windows.Forms.Label lblAsksBenchmark;
        private System.Windows.Forms.DataGridView gridAsks;
        private System.Windows.Forms.Panel pnlBids;
        private System.Windows.Forms.Label lblBidsTitle;
        private System.Windows.Forms.Label lblBidsBenchmark;
        private System.Windows.Forms.DataGridView gridBids;
    }
}
