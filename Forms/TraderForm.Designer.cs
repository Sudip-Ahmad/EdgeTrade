namespace EdgeTrade.Forms
{
    partial class TraderForm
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
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblAppTagline = new System.Windows.Forms.Label();
            this.pnlUserCard = new System.Windows.Forms.Panel();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserHandle = new System.Windows.Forms.Label();
            this.lblUserStatCaption = new System.Windows.Forms.Label();
            this.lblUserStat = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.btnMarketplace = new EdgeTrade.Controls.MenuButton();
            this.btnWallets = new EdgeTrade.Controls.MenuButton();
            this.btnMyOrders = new EdgeTrade.Controls.MenuButton();
            this.btnAnalytics = new EdgeTrade.Controls.MenuButton();
            this.btnHistory = new EdgeTrade.Controls.MenuButton();
            this.btnSettings = new EdgeTrade.Controls.MenuButton();
            this.lblRates = new System.Windows.Forms.Label();
            this.btnRefreshRates = new System.Windows.Forms.Button();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.pnlContent.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlUserCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(240, 0);
            this.pnlContent.Padding = new System.Windows.Forms.Padding(24, 20, 24, 12);
            this.pnlContent.Size = new System.Drawing.Size(1040, 772);
            this.pnlContent.Name = "pnlContent";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.lblAppTagline);
            this.pnlSidebar.Controls.Add(this.pnlUserCard);
            this.pnlSidebar.Controls.Add(this.lblMenu);
            this.pnlSidebar.Controls.Add(this.btnMarketplace);
            this.pnlSidebar.Controls.Add(this.btnWallets);
            this.pnlSidebar.Controls.Add(this.btnMyOrders);
            this.pnlSidebar.Controls.Add(this.btnAnalytics);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnSettings);
            this.pnlSidebar.Controls.Add(this.lblRates);
            this.pnlSidebar.Controls.Add(this.btnRefreshRates);
            this.pnlSidebar.Controls.Add(this.btnSignOut);
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(240, 772);
            this.pnlSidebar.Name = "pnlSidebar";
            // 
            // pnlStatus
            // 
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.pnlStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Location = new System.Drawing.Point(0, 772);
            this.pnlStatus.Size = new System.Drawing.Size(1280, 28);
            this.pnlStatus.Name = "pnlStatus";
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1280, 28);
            this.lblStatus.Text = "Connected to EdgeTradeDB";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Name = "lblStatus";
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.picLogo.Image = global::EdgeTrade.Properties.Resources.Logo;
            this.picLogo.Location = new System.Drawing.Point(16, 18);
            this.picLogo.Padding = new System.Windows.Forms.Padding(4);
            this.picLogo.Size = new System.Drawing.Size(44, 44);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Name = "picLogo";
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblAppName.Location = new System.Drawing.Point(68, 18);
            this.lblAppName.Text = "EdgeTrade";
            this.lblAppName.Name = "lblAppName";
            // 
            // lblAppTagline
            // 
            this.lblAppTagline.AutoSize = true;
            this.lblAppTagline.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblAppTagline.Location = new System.Drawing.Point(70, 44);
            this.lblAppTagline.Text = "P2P FX exchange";
            this.lblAppTagline.Name = "lblAppTagline";
            // 
            // pnlUserCard
            // 
            this.pnlUserCard.Controls.Add(this.lblUserName);
            this.pnlUserCard.Controls.Add(this.lblUserHandle);
            this.pnlUserCard.Controls.Add(this.lblUserStatCaption);
            this.pnlUserCard.Controls.Add(this.lblUserStat);
            this.pnlUserCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlUserCard.Location = new System.Drawing.Point(16, 78);
            this.pnlUserCard.Size = new System.Drawing.Size(208, 104);
            this.pnlUserCard.Name = "pnlUserCard";
            // 
            // lblUserName
            // 
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblUserName.Location = new System.Drawing.Point(12, 10);
            this.lblUserName.Size = new System.Drawing.Size(188, 22);
            this.lblUserName.Text = "Full name";
            this.lblUserName.Name = "lblUserName";
            // 
            // lblUserHandle
            // 
            this.lblUserHandle.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserHandle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblUserHandle.Location = new System.Drawing.Point(12, 32);
            this.lblUserHandle.Size = new System.Drawing.Size(188, 18);
            this.lblUserHandle.Text = "@username";
            this.lblUserHandle.Name = "lblUserHandle";
            // 
            // lblUserStatCaption
            // 
            this.lblUserStatCaption.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserStatCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblUserStatCaption.Location = new System.Drawing.Point(12, 56);
            this.lblUserStatCaption.Size = new System.Drawing.Size(188, 18);
            this.lblUserStatCaption.Text = "Est. portfolio";
            this.lblUserStatCaption.Name = "lblUserStatCaption";
            // 
            // lblUserStat
            // 
            this.lblUserStat.Font = new System.Drawing.Font("Bahnschrift SemiBold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserStat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblUserStat.Location = new System.Drawing.Point(12, 74);
            this.lblUserStat.Size = new System.Drawing.Size(188, 24);
            this.lblUserStat.Text = "0.00";
            this.lblUserStat.Name = "lblUserStat";
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblMenu.Location = new System.Drawing.Point(18, 200);
            this.lblMenu.Text = "MENU";
            this.lblMenu.Name = "lblMenu";
            // 
            // btnMarketplace
            // 
            this.btnMarketplace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.btnMarketplace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarketplace.FlatAppearance.BorderSize = 0;
            this.btnMarketplace.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnMarketplace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarketplace.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarketplace.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnMarketplace.Location = new System.Drawing.Point(16, 222);
            this.btnMarketplace.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMarketplace.Size = new System.Drawing.Size(208, 40);
            this.btnMarketplace.TabIndex = 0;
            this.btnMarketplace.Text = "Marketplace";
            this.btnMarketplace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMarketplace.UseVisualStyleBackColor = false;
            this.btnMarketplace.Name = "btnMarketplace";
            this.btnMarketplace.Click += new System.EventHandler(this.btnMarketplace_Click);
            // 
            // btnWallets
            // 
            this.btnWallets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.btnWallets.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWallets.FlatAppearance.BorderSize = 0;
            this.btnWallets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnWallets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWallets.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWallets.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnWallets.Location = new System.Drawing.Point(16, 268);
            this.btnWallets.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnWallets.Size = new System.Drawing.Size(208, 40);
            this.btnWallets.TabIndex = 1;
            this.btnWallets.Text = "Wallets";
            this.btnWallets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnWallets.UseVisualStyleBackColor = false;
            this.btnWallets.Name = "btnWallets";
            this.btnWallets.Click += new System.EventHandler(this.btnWallets_Click);
            // 
            // btnMyOrders
            // 
            this.btnMyOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.btnMyOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyOrders.FlatAppearance.BorderSize = 0;
            this.btnMyOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnMyOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyOrders.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMyOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnMyOrders.Location = new System.Drawing.Point(16, 314);
            this.btnMyOrders.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnMyOrders.Size = new System.Drawing.Size(208, 40);
            this.btnMyOrders.TabIndex = 2;
            this.btnMyOrders.Text = "My orders && trades";
            this.btnMyOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyOrders.UseVisualStyleBackColor = false;
            this.btnMyOrders.Name = "btnMyOrders";
            this.btnMyOrders.Click += new System.EventHandler(this.btnMyOrders_Click);
            // 
            // btnAnalytics
            // 
            this.btnAnalytics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.btnAnalytics.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalytics.FlatAppearance.BorderSize = 0;
            this.btnAnalytics.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnAnalytics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalytics.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalytics.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnAnalytics.Location = new System.Drawing.Point(16, 360);
            this.btnAnalytics.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnAnalytics.Size = new System.Drawing.Size(208, 40);
            this.btnAnalytics.TabIndex = 3;
            this.btnAnalytics.Text = "Analytics";
            this.btnAnalytics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnalytics.UseVisualStyleBackColor = false;
            this.btnAnalytics.Name = "btnAnalytics";
            this.btnAnalytics.Click += new System.EventHandler(this.btnAnalytics_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnHistory.Location = new System.Drawing.Point(16, 406);
            this.btnHistory.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnHistory.Size = new System.Drawing.Size(208, 40);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "History";
            this.btnHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnSettings.Location = new System.Drawing.Point(16, 452);
            this.btnSettings.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(208, 40);
            this.btnSettings.TabIndex = 5;
            this.btnSettings.Text = "Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // lblRates
            // 
            this.lblRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblRates.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblRates.Location = new System.Drawing.Point(18, 652);
            this.lblRates.Size = new System.Drawing.Size(206, 18);
            this.lblRates.Text = "Rates: loading...";
            this.lblRates.Name = "lblRates";
            // 
            // btnRefreshRates
            // 
            this.btnRefreshRates.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnRefreshRates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnRefreshRates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshRates.FlatAppearance.BorderSize = 0;
            this.btnRefreshRates.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnRefreshRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshRates.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshRates.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnRefreshRates.Location = new System.Drawing.Point(16, 674);
            this.btnRefreshRates.Size = new System.Drawing.Size(208, 34);
            this.btnRefreshRates.TabIndex = 6;
            this.btnRefreshRates.Text = "Refresh rates";
            this.btnRefreshRates.UseVisualStyleBackColor = false;
            this.btnRefreshRates.Name = "btnRefreshRates";
            this.btnRefreshRates.Click += new System.EventHandler(this.btnRefreshRates_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnSignOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnSignOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnSignOut.FlatAppearance.BorderSize = 1;
            this.btnSignOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(24)))), ((int)(((byte)(56)))));
            this.btnSignOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignOut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnSignOut.Location = new System.Drawing.Point(16, 718);
            this.btnSignOut.Size = new System.Drawing.Size(208, 38);
            this.btnSignOut.TabIndex = 7;
            this.btnSignOut.Text = "Sign out";
            this.btnSignOut.UseVisualStyleBackColor = false;
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // TraderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlStatus);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Icon = global::EdgeTrade.Properties.Resources.AppIcon;
            this.MinimumSize = new System.Drawing.Size(1180, 760);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EdgeTrade - Trader";
            this.Name = "TraderForm";
            this.Load += new System.EventHandler(this.TraderForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlStatus.PerformLayout();
            this.pnlUserCard.ResumeLayout(false);
            this.pnlUserCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppTagline;
        private System.Windows.Forms.Panel pnlUserCard;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserHandle;
        private System.Windows.Forms.Label lblUserStatCaption;
        private System.Windows.Forms.Label lblUserStat;
        private System.Windows.Forms.Label lblMenu;
        private EdgeTrade.Controls.MenuButton btnMarketplace;
        private EdgeTrade.Controls.MenuButton btnWallets;
        private EdgeTrade.Controls.MenuButton btnMyOrders;
        private EdgeTrade.Controls.MenuButton btnAnalytics;
        private EdgeTrade.Controls.MenuButton btnHistory;
        private EdgeTrade.Controls.MenuButton btnSettings;
        private System.Windows.Forms.Label lblRates;
        private System.Windows.Forms.Button btnRefreshRates;
        private System.Windows.Forms.Button btnSignOut;
    }
}
