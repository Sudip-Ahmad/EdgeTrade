namespace EdgeTrade.Forms
{
    partial class WalletsPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new EdgeTrade.Controls.GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.pnlTotalValue = new System.Windows.Forms.Panel();
            this.lblTotalValueCaption = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.pnlAvailableValue = new System.Windows.Forms.Panel();
            this.lblAvailableValueCaption = new System.Windows.Forms.Label();
            this.lblAvailableValue = new System.Windows.Forms.Label();
            this.pnlEscrowValue = new System.Windows.Forms.Panel();
            this.lblEscrowValueCaption = new System.Windows.Forms.Label();
            this.lblEscrowValue = new System.Windows.Forms.Label();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.dgvWallets = new EdgeTrade.Controls.ThemedGrid();
            this.colWalletCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWalletName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWalletAvailable = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWalletEscrow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWalletTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWalletValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            dataGridViewCellStyle3.Format = "N2";
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.pnlHeader.SuspendLayout();
            this.pnlTotalValue.SuspendLayout();
            this.pnlAvailableValue.SuspendLayout();
            this.pnlEscrowValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWallets)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.btnDeposit);
            this.pnlHeader.Controls.Add(this.btnWithdraw);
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
            this.lblTitle.Text = "Wallets";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "Available money can be spent. Escrow is money locked by your ads and by trades that are on hold.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // btnDeposit
            // 
            this.btnDeposit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnDeposit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btnDeposit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeposit.FlatAppearance.BorderSize = 0;
            this.btnDeposit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeposit.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnDeposit.Location = new System.Drawing.Point(854, 22);
            this.btnDeposit.Size = new System.Drawing.Size(120, 40);
            this.btnDeposit.TabIndex = 0;
            this.btnDeposit.Text = "+  Deposit";
            this.btnDeposit.UseVisualStyleBackColor = false;
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // btnWithdraw
            // 
            this.btnWithdraw.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnWithdraw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnWithdraw.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWithdraw.FlatAppearance.BorderSize = 0;
            this.btnWithdraw.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWithdraw.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWithdraw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnWithdraw.Location = new System.Drawing.Point(732, 22);
            this.btnWithdraw.Size = new System.Drawing.Size(110, 40);
            this.btnWithdraw.TabIndex = 1;
            this.btnWithdraw.Text = "Withdraw";
            this.btnWithdraw.UseVisualStyleBackColor = false;
            this.btnWithdraw.Name = "btnWithdraw";
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);
            // 
            // pnlTotalValue
            // 
            this.pnlTotalValue.Controls.Add(this.lblTotalValueCaption);
            this.pnlTotalValue.Controls.Add(this.lblTotalValue);
            this.pnlTotalValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlTotalValue.Location = new System.Drawing.Point(0, 100);
            this.pnlTotalValue.Size = new System.Drawing.Size(320, 84);
            this.pnlTotalValue.Name = "pnlTotalValue";
            // 
            // lblTotalValueCaption
            // 
            this.lblTotalValueCaption.AutoSize = true;
            this.lblTotalValueCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalValueCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblTotalValueCaption.Location = new System.Drawing.Point(16, 14);
            this.lblTotalValueCaption.Text = "TOTAL VALUE";
            this.lblTotalValueCaption.Name = "lblTotalValueCaption";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTotalValue.Location = new System.Drawing.Point(16, 36);
            this.lblTotalValue.Text = "0.00";
            this.lblTotalValue.Name = "lblTotalValue";
            // 
            // pnlAvailableValue
            // 
            this.pnlAvailableValue.Controls.Add(this.lblAvailableValueCaption);
            this.pnlAvailableValue.Controls.Add(this.lblAvailableValue);
            this.pnlAvailableValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlAvailableValue.Location = new System.Drawing.Point(336, 100);
            this.pnlAvailableValue.Size = new System.Drawing.Size(320, 84);
            this.pnlAvailableValue.Name = "pnlAvailableValue";
            // 
            // lblAvailableValueCaption
            // 
            this.lblAvailableValueCaption.AutoSize = true;
            this.lblAvailableValueCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableValueCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblAvailableValueCaption.Location = new System.Drawing.Point(16, 14);
            this.lblAvailableValueCaption.Text = "AVAILABLE";
            this.lblAvailableValueCaption.Name = "lblAvailableValueCaption";
            // 
            // lblAvailableValue
            // 
            this.lblAvailableValue.AutoSize = true;
            this.lblAvailableValue.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.lblAvailableValue.Location = new System.Drawing.Point(16, 36);
            this.lblAvailableValue.Text = "0.00";
            this.lblAvailableValue.Name = "lblAvailableValue";
            // 
            // pnlEscrowValue
            // 
            this.pnlEscrowValue.Controls.Add(this.lblEscrowValueCaption);
            this.pnlEscrowValue.Controls.Add(this.lblEscrowValue);
            this.pnlEscrowValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlEscrowValue.Location = new System.Drawing.Point(672, 100);
            this.pnlEscrowValue.Size = new System.Drawing.Size(320, 84);
            this.pnlEscrowValue.Name = "pnlEscrowValue";
            // 
            // lblEscrowValueCaption
            // 
            this.lblEscrowValueCaption.AutoSize = true;
            this.lblEscrowValueCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscrowValueCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblEscrowValueCaption.Location = new System.Drawing.Point(16, 14);
            this.lblEscrowValueCaption.Text = "IN ESCROW";
            this.lblEscrowValueCaption.Name = "lblEscrowValueCaption";
            // 
            // lblEscrowValue
            // 
            this.lblEscrowValue.AutoSize = true;
            this.lblEscrowValue.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscrowValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblEscrowValue.Location = new System.Drawing.Point(16, 36);
            this.lblEscrowValue.Text = "0.00";
            this.lblEscrowValue.Name = "lblEscrowValue";
            // 
            // lblGridTitle
            // 
            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblGridTitle.Location = new System.Drawing.Point(2, 204);
            this.lblGridTitle.Text = "Your currencies";
            this.lblGridTitle.Name = "lblGridTitle";
            // 
            // dgvWallets
            // 
            this.dgvWallets.AllowUserToAddRows = false;
            this.dgvWallets.AllowUserToDeleteRows = false;
            this.dgvWallets.AllowUserToResizeRows = false;
            this.dgvWallets.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvWallets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWallets.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvWallets.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWallets.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvWallets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvWallets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvWallets.ColumnHeadersHeight = 40;
            this.dgvWallets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvWallets.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colWalletCode,
                this.colWalletName,
                this.colWalletAvailable,
                this.colWalletEscrow,
                this.colWalletTotal,
                this.colWalletValue});
            this.dgvWallets.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvWallets.EnableHeadersVisualStyles = false;
            this.dgvWallets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvWallets.Location = new System.Drawing.Point(0, 236);
            this.dgvWallets.MultiSelect = false;
            this.dgvWallets.ReadOnly = true;
            this.dgvWallets.RowHeadersVisible = false;
            this.dgvWallets.RowTemplate.Height = 44;
            this.dgvWallets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWallets.Size = new System.Drawing.Size(992, 504);
            this.dgvWallets.TabIndex = 2;
            this.dgvWallets.Name = "dgvWallets";
            // 
            // colWalletCode
            // 
            this.colWalletCode.DataPropertyName = "CurrencyCode";
            this.colWalletCode.FillWeight = 60F;
            this.colWalletCode.HeaderText = "CURRENCY";
            this.colWalletCode.Name = "colWalletCode";
            this.colWalletCode.ReadOnly = true;
            // 
            // colWalletName
            // 
            this.colWalletName.DataPropertyName = "CurrencyName";
            this.colWalletName.FillWeight = 140F;
            this.colWalletName.HeaderText = "NAME";
            this.colWalletName.Name = "colWalletName";
            this.colWalletName.ReadOnly = true;
            // 
            // colWalletAvailable
            // 
            this.colWalletAvailable.DataPropertyName = "AvailableBalance";
            this.colWalletAvailable.DefaultCellStyle = dataGridViewCellStyle3;
            this.colWalletAvailable.FillWeight = 100F;
            this.colWalletAvailable.HeaderText = "AVAILABLE";
            this.colWalletAvailable.Name = "colWalletAvailable";
            this.colWalletAvailable.ReadOnly = true;
            // 
            // colWalletEscrow
            // 
            this.colWalletEscrow.DataPropertyName = "EscrowBalance";
            this.colWalletEscrow.DefaultCellStyle = dataGridViewCellStyle4;
            this.colWalletEscrow.FillWeight = 100F;
            this.colWalletEscrow.HeaderText = "IN ESCROW";
            this.colWalletEscrow.Name = "colWalletEscrow";
            this.colWalletEscrow.ReadOnly = true;
            // 
            // colWalletTotal
            // 
            this.colWalletTotal.DataPropertyName = "Total";
            this.colWalletTotal.DefaultCellStyle = dataGridViewCellStyle5;
            this.colWalletTotal.FillWeight = 100F;
            this.colWalletTotal.HeaderText = "TOTAL";
            this.colWalletTotal.Name = "colWalletTotal";
            this.colWalletTotal.ReadOnly = true;
            // 
            // colWalletValue
            // 
            this.colWalletValue.DataPropertyName = "ValueInBase";
            this.colWalletValue.DefaultCellStyle = dataGridViewCellStyle6;
            this.colWalletValue.FillWeight = 110F;
            this.colWalletValue.HeaderText = "VALUE";
            this.colWalletValue.Name = "colWalletValue";
            this.colWalletValue.ReadOnly = true;
            // 
            // WalletsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlTotalValue);
            this.Controls.Add(this.pnlAvailableValue);
            this.Controls.Add(this.pnlEscrowValue);
            this.Controls.Add(this.lblGridTitle);
            this.Controls.Add(this.dgvWallets);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "WalletsPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.WalletsPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWallets)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTotalValue.ResumeLayout(false);
            this.pnlTotalValue.PerformLayout();
            this.pnlAvailableValue.ResumeLayout(false);
            this.pnlAvailableValue.PerformLayout();
            this.pnlEscrowValue.ResumeLayout(false);
            this.pnlEscrowValue.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.Panel pnlTotalValue;
        private System.Windows.Forms.Label lblTotalValueCaption;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Panel pnlAvailableValue;
        private System.Windows.Forms.Label lblAvailableValueCaption;
        private System.Windows.Forms.Label lblAvailableValue;
        private System.Windows.Forms.Panel pnlEscrowValue;
        private System.Windows.Forms.Label lblEscrowValueCaption;
        private System.Windows.Forms.Label lblEscrowValue;
        private System.Windows.Forms.Label lblGridTitle;
        private EdgeTrade.Controls.ThemedGrid dgvWallets;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWalletCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWalletName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWalletAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWalletEscrow;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWalletTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWalletValue;
    }
}
