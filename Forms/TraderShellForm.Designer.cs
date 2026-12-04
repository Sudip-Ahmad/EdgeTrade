namespace EdgeTrade.Forms
{
    partial class TraderShellForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlRibbon = new System.Windows.Forms.Panel();
            this.flpTickers = new System.Windows.Forms.FlowLayoutPanel();
            this.flpRibbonRight = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnRefreshApi = new System.Windows.Forms.Button();
            this.lblApiStatus = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlNav = new System.Windows.Forms.Panel();
            this.btnNavAnalytics = new System.Windows.Forms.Button();
            this.btnNavMarketplace = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.tmrLiveRates = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlRibbon.SuspendLayout();
            this.flpRibbonRight.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlRibbon
            //
            this.pnlRibbon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlRibbon.Controls.Add(this.flpTickers);
            this.pnlRibbon.Controls.Add(this.flpRibbonRight);
            this.pnlRibbon.Controls.Add(this.lblLogo);
            this.pnlRibbon.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRibbon.Location = new System.Drawing.Point(0, 0);
            this.pnlRibbon.Name = "pnlRibbon";
            this.pnlRibbon.Size = new System.Drawing.Size(1280, 56);
            this.pnlRibbon.TabIndex = 0;
            //
            // flpTickers
            //
            this.flpTickers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpTickers.Location = new System.Drawing.Point(150, 0);
            this.flpTickers.Name = "flpTickers";
            this.flpTickers.Size = new System.Drawing.Size(540, 56);
            this.flpTickers.TabIndex = 1;
            this.flpTickers.WrapContents = false;
            //
            // flpRibbonRight
            //
            this.flpRibbonRight.Controls.Add(this.btnLogout);
            this.flpRibbonRight.Controls.Add(this.lblUser);
            this.flpRibbonRight.Controls.Add(this.btnRefreshApi);
            this.flpRibbonRight.Controls.Add(this.lblApiStatus);
            this.flpRibbonRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpRibbonRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpRibbonRight.Location = new System.Drawing.Point(690, 0);
            this.flpRibbonRight.Name = "flpRibbonRight";
            this.flpRibbonRight.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.flpRibbonRight.Size = new System.Drawing.Size(590, 56);
            this.flpRibbonRight.TabIndex = 2;
            this.flpRibbonRight.WrapContents = false;
            //
            // btnLogout
            //
            this.btnLogout.Location = new System.Drawing.Point(503, 12);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4, 12, 4, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(72, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            //
            // lblUser
            //
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.lblUser.Location = new System.Drawing.Point(400, 19);
            this.lblUser.Margin = new System.Windows.Forms.Padding(8, 19, 8, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(91, 15);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Trader · BDT";
            //
            // btnRefreshApi
            //
            this.btnRefreshApi.Location = new System.Drawing.Point(290, 12);
            this.btnRefreshApi.Margin = new System.Windows.Forms.Padding(4, 12, 4, 0);
            this.btnRefreshApi.Name = "btnRefreshApi";
            this.btnRefreshApi.Size = new System.Drawing.Size(98, 30);
            this.btnRefreshApi.TabIndex = 1;
            this.btnRefreshApi.Text = "Refresh API";
            this.btnRefreshApi.Click += new System.EventHandler(this.btnRefreshApi_Click);
            //
            // lblApiStatus
            //
            this.lblApiStatus.AutoSize = true;
            this.lblApiStatus.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblApiStatus.Location = new System.Drawing.Point(120, 16);
            this.lblApiStatus.Margin = new System.Windows.Forms.Padding(4, 16, 4, 0);
            this.lblApiStatus.Name = "lblApiStatus";
            this.lblApiStatus.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.lblApiStatus.Size = new System.Drawing.Size(162, 21);
            this.lblApiStatus.TabIndex = 0;
            this.lblApiStatus.Text = "OFFLINE CACHE";
            //
            // lblLogo
            //
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(213)))), ((int)(((byte)(53)))));
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.lblLogo.Size = new System.Drawing.Size(150, 56);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "EdgeTrade";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlNav
            //
            this.pnlNav.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(32)))));
            this.pnlNav.Controls.Add(this.btnNavAnalytics);
            this.pnlNav.Controls.Add(this.btnNavMarketplace);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNav.Location = new System.Drawing.Point(0, 56);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Padding = new System.Windows.Forms.Padding(8, 0, 0, 1);
            this.pnlNav.Size = new System.Drawing.Size(1280, 40);
            this.pnlNav.TabIndex = 1;
            //
            // btnNavAnalytics
            //
            this.btnNavAnalytics.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnNavAnalytics.Location = new System.Drawing.Point(128, 0);
            this.btnNavAnalytics.Name = "btnNavAnalytics";
            this.btnNavAnalytics.Size = new System.Drawing.Size(120, 39);
            this.btnNavAnalytics.TabIndex = 1;
            this.btnNavAnalytics.Text = "Analytics";
            this.btnNavAnalytics.Click += new System.EventHandler(this.btnNavAnalytics_Click);
            //
            // btnNavMarketplace
            //
            this.btnNavMarketplace.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnNavMarketplace.Location = new System.Drawing.Point(8, 0);
            this.btnNavMarketplace.Name = "btnNavMarketplace";
            this.btnNavMarketplace.Size = new System.Drawing.Size(120, 39);
            this.btnNavMarketplace.TabIndex = 0;
            this.btnNavMarketplace.Text = "Marketplace";
            this.btnNavMarketplace.Click += new System.EventHandler(this.btnNavMarketplace_Click);
            //
            // pnlContent
            //
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 96);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(12);
            this.pnlContent.Size = new System.Drawing.Size(1280, 664);
            this.pnlContent.TabIndex = 2;
            //
            // tmrLiveRates
            //
            this.tmrLiveRates.Interval = 30000;
            this.tmrLiveRates.Tick += new System.EventHandler(this.tmrLiveRates_Tick);
            //
            // TraderShellForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(14)))), ((int)(((byte)(17)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlNav);
            this.Controls.Add(this.pnlRibbon);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.MinimumSize = new System.Drawing.Size(1100, 640);
            this.Name = "TraderShellForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EdgeTrade";
            this.pnlRibbon.ResumeLayout(false);
            this.flpRibbonRight.ResumeLayout(false);
            this.flpRibbonRight.PerformLayout();
            this.pnlNav.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRibbon;
        private System.Windows.Forms.FlowLayoutPanel flpTickers;
        private System.Windows.Forms.FlowLayoutPanel flpRibbonRight;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnRefreshApi;
        private System.Windows.Forms.Label lblApiStatus;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.Button btnNavAnalytics;
        private System.Windows.Forms.Button btnNavMarketplace;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Timer tmrLiveRates;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
