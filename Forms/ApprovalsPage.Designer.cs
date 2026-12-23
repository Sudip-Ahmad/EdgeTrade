namespace EdgeTrade.Forms
{
    partial class ApprovalsPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new EdgeTrade.Controls.GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTradesTitle = new System.Windows.Forms.Label();
            this.btnRejectTrade = new System.Windows.Forms.Button();
            this.btnApproveTrade = new System.Windows.Forms.Button();
            this.dgvTrades = new EdgeTrade.Controls.ThemedGrid();
            this.colHeldId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldBuyer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldSeller = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldPriceCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeldCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDepositsTitle = new System.Windows.Forms.Label();
            this.btnRejectDeposit = new System.Windows.Forms.Button();
            this.btnApproveDeposit = new System.Windows.Forms.Button();
            this.dgvDeposits = new EdgeTrade.Controls.ThemedGrid();
            this.colDepositId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepositUser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepositAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepositCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepositMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepositReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepositCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            dataGridViewCellStyle4.Format = "N4";
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle7.Format = "dd MMM  HH:mm";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle8.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI Variable Text", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            dataGridViewCellStyle10.Format = "N2";
            dataGridViewCellStyle11.Format = "dd MMM yyyy  HH:mm";
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeposits)).BeginInit();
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
            this.lblTitle.Text = "Approvals";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "Release P2P trades after the seller confirms the payment, and approve deposits after checking the reference.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // lblTradesTitle
            // 
            this.lblTradesTitle.AutoSize = true;
            this.lblTradesTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTradesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTradesTitle.Location = new System.Drawing.Point(2, 106);
            this.lblTradesTitle.Text = "P2P trades held by EdgeTrade";
            this.lblTradesTitle.Name = "lblTradesTitle";
            // 
            // btnRejectTrade
            // 
            this.btnRejectTrade.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnRejectTrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnRejectTrade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectTrade.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnRejectTrade.FlatAppearance.BorderSize = 1;
            this.btnRejectTrade.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(24)))), ((int)(((byte)(56)))));
            this.btnRejectTrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectTrade.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectTrade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnRejectTrade.Location = new System.Drawing.Point(882, 98);
            this.btnRejectTrade.Size = new System.Drawing.Size(110, 36);
            this.btnRejectTrade.TabIndex = 0;
            this.btnRejectTrade.Text = "Reject";
            this.btnRejectTrade.UseVisualStyleBackColor = false;
            this.btnRejectTrade.Name = "btnRejectTrade";
            this.btnRejectTrade.Click += new System.EventHandler(this.btnRejectTrade_Click);
            // 
            // btnApproveTrade
            // 
            this.btnApproveTrade.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnApproveTrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnApproveTrade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApproveTrade.FlatAppearance.BorderSize = 0;
            this.btnApproveTrade.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnApproveTrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveTrade.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveTrade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnApproveTrade.Location = new System.Drawing.Point(760, 98);
            this.btnApproveTrade.Size = new System.Drawing.Size(110, 36);
            this.btnApproveTrade.TabIndex = 1;
            this.btnApproveTrade.Text = "Approve";
            this.btnApproveTrade.UseVisualStyleBackColor = false;
            this.btnApproveTrade.Name = "btnApproveTrade";
            this.btnApproveTrade.Click += new System.EventHandler(this.btnApproveTrade_Click);
            // 
            // dgvTrades
            // 
            this.dgvTrades.AllowUserToAddRows = false;
            this.dgvTrades.AllowUserToDeleteRows = false;
            this.dgvTrades.AllowUserToResizeRows = false;
            this.dgvTrades.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvTrades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrades.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvTrades.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTrades.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTrades.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTrades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTrades.ColumnHeadersHeight = 40;
            this.dgvTrades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTrades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHeldId,
                this.colHeldBuyer,
                this.colHeldSeller,
                this.colHeldCurrency,
                this.colHeldQuantity,
                this.colHeldPrice,
                this.colHeldTotal,
                this.colHeldPriceCurrency,
                this.colHeldFee,
                this.colHeldPayment,
                this.colHeldStatus,
                this.colHeldCreated});
            this.dgvTrades.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTrades.EnableHeadersVisualStyles = false;
            this.dgvTrades.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvTrades.Location = new System.Drawing.Point(0, 142);
            this.dgvTrades.MultiSelect = false;
            this.dgvTrades.ReadOnly = true;
            this.dgvTrades.RowHeadersVisible = false;
            this.dgvTrades.RowTemplate.Height = 44;
            this.dgvTrades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrades.Size = new System.Drawing.Size(992, 280);
            this.dgvTrades.TabIndex = 2;
            this.dgvTrades.Name = "dgvTrades";
            this.dgvTrades.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTrades_CellFormatting);
            // 
            // colHeldId
            // 
            this.colHeldId.DataPropertyName = "TradeId";
            this.colHeldId.FillWeight = 60F;
            this.colHeldId.HeaderText = "TRADE #";
            this.colHeldId.Name = "colHeldId";
            this.colHeldId.ReadOnly = true;
            // 
            // colHeldBuyer
            // 
            this.colHeldBuyer.DataPropertyName = "Buyer";
            this.colHeldBuyer.FillWeight = 80F;
            this.colHeldBuyer.HeaderText = "BUYER";
            this.colHeldBuyer.Name = "colHeldBuyer";
            this.colHeldBuyer.ReadOnly = true;
            // 
            // colHeldSeller
            // 
            this.colHeldSeller.DataPropertyName = "Seller";
            this.colHeldSeller.FillWeight = 80F;
            this.colHeldSeller.HeaderText = "SELLER";
            this.colHeldSeller.Name = "colHeldSeller";
            this.colHeldSeller.ReadOnly = true;
            // 
            // colHeldCurrency
            // 
            this.colHeldCurrency.DataPropertyName = "Currency";
            this.colHeldCurrency.FillWeight = 65F;
            this.colHeldCurrency.HeaderText = "CURRENCY";
            this.colHeldCurrency.Name = "colHeldCurrency";
            this.colHeldCurrency.ReadOnly = true;
            // 
            // colHeldQuantity
            // 
            this.colHeldQuantity.DataPropertyName = "Quantity";
            this.colHeldQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            this.colHeldQuantity.FillWeight = 75F;
            this.colHeldQuantity.HeaderText = "QUANTITY";
            this.colHeldQuantity.Name = "colHeldQuantity";
            this.colHeldQuantity.ReadOnly = true;
            // 
            // colHeldPrice
            // 
            this.colHeldPrice.DataPropertyName = "Price";
            this.colHeldPrice.DefaultCellStyle = dataGridViewCellStyle4;
            this.colHeldPrice.FillWeight = 75F;
            this.colHeldPrice.HeaderText = "PRICE";
            this.colHeldPrice.Name = "colHeldPrice";
            this.colHeldPrice.ReadOnly = true;
            // 
            // colHeldTotal
            // 
            this.colHeldTotal.DataPropertyName = "Total";
            this.colHeldTotal.DefaultCellStyle = dataGridViewCellStyle5;
            this.colHeldTotal.FillWeight = 85F;
            this.colHeldTotal.HeaderText = "TOTAL";
            this.colHeldTotal.Name = "colHeldTotal";
            this.colHeldTotal.ReadOnly = true;
            // 
            // colHeldPriceCurrency
            // 
            this.colHeldPriceCurrency.DataPropertyName = "PriceCurrency";
            this.colHeldPriceCurrency.FillWeight = 45F;
            this.colHeldPriceCurrency.HeaderText = "";
            this.colHeldPriceCurrency.Name = "colHeldPriceCurrency";
            this.colHeldPriceCurrency.ReadOnly = true;
            // 
            // colHeldFee
            // 
            this.colHeldFee.DataPropertyName = "Fee";
            this.colHeldFee.DefaultCellStyle = dataGridViewCellStyle6;
            this.colHeldFee.FillWeight = 65F;
            this.colHeldFee.HeaderText = "FEE";
            this.colHeldFee.Name = "colHeldFee";
            this.colHeldFee.ReadOnly = true;
            // 
            // colHeldPayment
            // 
            this.colHeldPayment.DataPropertyName = "Payment";
            this.colHeldPayment.FillWeight = 105F;
            this.colHeldPayment.HeaderText = "PAYMENT";
            this.colHeldPayment.Name = "colHeldPayment";
            this.colHeldPayment.ReadOnly = true;
            // 
            // colHeldStatus
            // 
            this.colHeldStatus.DataPropertyName = "Status";
            this.colHeldStatus.FillWeight = 130F;
            this.colHeldStatus.HeaderText = "STATUS";
            this.colHeldStatus.Name = "colHeldStatus";
            this.colHeldStatus.ReadOnly = true;
            // 
            // colHeldCreated
            // 
            this.colHeldCreated.DataPropertyName = "CreatedAt";
            this.colHeldCreated.DefaultCellStyle = dataGridViewCellStyle7;
            this.colHeldCreated.FillWeight = 100F;
            this.colHeldCreated.HeaderText = "OPENED";
            this.colHeldCreated.Name = "colHeldCreated";
            this.colHeldCreated.ReadOnly = true;
            // 
            // lblDepositsTitle
            // 
            this.lblDepositsTitle.AutoSize = true;
            this.lblDepositsTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepositsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblDepositsTitle.Location = new System.Drawing.Point(2, 446);
            this.lblDepositsTitle.Text = "Deposit requests";
            this.lblDepositsTitle.Name = "lblDepositsTitle";
            // 
            // btnRejectDeposit
            // 
            this.btnRejectDeposit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnRejectDeposit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnRejectDeposit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectDeposit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnRejectDeposit.FlatAppearance.BorderSize = 1;
            this.btnRejectDeposit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(24)))), ((int)(((byte)(56)))));
            this.btnRejectDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectDeposit.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRejectDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnRejectDeposit.Location = new System.Drawing.Point(882, 438);
            this.btnRejectDeposit.Size = new System.Drawing.Size(110, 36);
            this.btnRejectDeposit.TabIndex = 3;
            this.btnRejectDeposit.Text = "Reject";
            this.btnRejectDeposit.UseVisualStyleBackColor = false;
            this.btnRejectDeposit.Name = "btnRejectDeposit";
            this.btnRejectDeposit.Click += new System.EventHandler(this.btnRejectDeposit_Click);
            // 
            // btnApproveDeposit
            // 
            this.btnApproveDeposit.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnApproveDeposit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnApproveDeposit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApproveDeposit.FlatAppearance.BorderSize = 0;
            this.btnApproveDeposit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnApproveDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveDeposit.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproveDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnApproveDeposit.Location = new System.Drawing.Point(760, 438);
            this.btnApproveDeposit.Size = new System.Drawing.Size(110, 36);
            this.btnApproveDeposit.TabIndex = 4;
            this.btnApproveDeposit.Text = "Approve";
            this.btnApproveDeposit.UseVisualStyleBackColor = false;
            this.btnApproveDeposit.Name = "btnApproveDeposit";
            this.btnApproveDeposit.Click += new System.EventHandler(this.btnApproveDeposit_Click);
            // 
            // dgvDeposits
            // 
            this.dgvDeposits.AllowUserToAddRows = false;
            this.dgvDeposits.AllowUserToDeleteRows = false;
            this.dgvDeposits.AllowUserToResizeRows = false;
            this.dgvDeposits.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvDeposits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeposits.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvDeposits.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDeposits.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDeposits.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDeposits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvDeposits.ColumnHeadersHeight = 40;
            this.dgvDeposits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDeposits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colDepositId,
                this.colDepositUser,
                this.colDepositAmount,
                this.colDepositCurrency,
                this.colDepositMethod,
                this.colDepositReference,
                this.colDepositCreated});
            this.dgvDeposits.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvDeposits.EnableHeadersVisualStyles = false;
            this.dgvDeposits.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvDeposits.Location = new System.Drawing.Point(0, 482);
            this.dgvDeposits.MultiSelect = false;
            this.dgvDeposits.ReadOnly = true;
            this.dgvDeposits.RowHeadersVisible = false;
            this.dgvDeposits.RowTemplate.Height = 44;
            this.dgvDeposits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeposits.Size = new System.Drawing.Size(992, 258);
            this.dgvDeposits.TabIndex = 5;
            this.dgvDeposits.Name = "dgvDeposits";
            // 
            // colDepositId
            // 
            this.colDepositId.DataPropertyName = "TransferId";
            this.colDepositId.FillWeight = 60F;
            this.colDepositId.HeaderText = "REQUEST #";
            this.colDepositId.Name = "colDepositId";
            this.colDepositId.ReadOnly = true;
            // 
            // colDepositUser
            // 
            this.colDepositUser.DataPropertyName = "Username";
            this.colDepositUser.FillWeight = 90F;
            this.colDepositUser.HeaderText = "TRADER";
            this.colDepositUser.Name = "colDepositUser";
            this.colDepositUser.ReadOnly = true;
            // 
            // colDepositAmount
            // 
            this.colDepositAmount.DataPropertyName = "Amount";
            this.colDepositAmount.DefaultCellStyle = dataGridViewCellStyle10;
            this.colDepositAmount.FillWeight = 90F;
            this.colDepositAmount.HeaderText = "AMOUNT";
            this.colDepositAmount.Name = "colDepositAmount";
            this.colDepositAmount.ReadOnly = true;
            // 
            // colDepositCurrency
            // 
            this.colDepositCurrency.DataPropertyName = "CurrencyCode";
            this.colDepositCurrency.FillWeight = 45F;
            this.colDepositCurrency.HeaderText = "";
            this.colDepositCurrency.Name = "colDepositCurrency";
            this.colDepositCurrency.ReadOnly = true;
            // 
            // colDepositMethod
            // 
            this.colDepositMethod.DataPropertyName = "Method";
            this.colDepositMethod.FillWeight = 90F;
            this.colDepositMethod.HeaderText = "METHOD";
            this.colDepositMethod.Name = "colDepositMethod";
            this.colDepositMethod.ReadOnly = true;
            // 
            // colDepositReference
            // 
            this.colDepositReference.DataPropertyName = "Reference";
            this.colDepositReference.FillWeight = 110F;
            this.colDepositReference.HeaderText = "REFERENCE";
            this.colDepositReference.Name = "colDepositReference";
            this.colDepositReference.ReadOnly = true;
            // 
            // colDepositCreated
            // 
            this.colDepositCreated.DataPropertyName = "CreatedAt";
            this.colDepositCreated.DefaultCellStyle = dataGridViewCellStyle11;
            this.colDepositCreated.FillWeight = 120F;
            this.colDepositCreated.HeaderText = "REQUESTED";
            this.colDepositCreated.Name = "colDepositCreated";
            this.colDepositCreated.ReadOnly = true;
            // 
            // ApprovalsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblTradesTitle);
            this.Controls.Add(this.btnRejectTrade);
            this.Controls.Add(this.btnApproveTrade);
            this.Controls.Add(this.dgvTrades);
            this.Controls.Add(this.lblDepositsTitle);
            this.Controls.Add(this.btnRejectDeposit);
            this.Controls.Add(this.btnApproveDeposit);
            this.Controls.Add(this.dgvDeposits);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "ApprovalsPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.ApprovalsPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeposits)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTradesTitle;
        private System.Windows.Forms.Button btnRejectTrade;
        private System.Windows.Forms.Button btnApproveTrade;
        private EdgeTrade.Controls.ThemedGrid dgvTrades;
        private System.Windows.Forms.Label lblDepositsTitle;
        private System.Windows.Forms.Button btnRejectDeposit;
        private System.Windows.Forms.Button btnApproveDeposit;
        private EdgeTrade.Controls.ThemedGrid dgvDeposits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldBuyer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldSeller;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldPriceCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeldCreated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositUser;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepositCreated;
    }
}
