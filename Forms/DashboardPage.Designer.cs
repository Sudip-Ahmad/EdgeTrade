namespace EdgeTrade.Forms
{
    partial class DashboardPage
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
            this.pnlHeader = new EdgeTrade.Controls.GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlVolume = new System.Windows.Forms.Panel();
            this.lblVolumeCaption = new System.Windows.Forms.Label();
            this.lblVolume = new System.Windows.Forms.Label();
            this.pnlFees = new System.Windows.Forms.Panel();
            this.lblFeesCaption = new System.Windows.Forms.Label();
            this.lblFees = new System.Windows.Forms.Label();
            this.pnlEscrow = new System.Windows.Forms.Panel();
            this.lblEscrowCaption = new System.Windows.Forms.Label();
            this.lblEscrow = new System.Windows.Forms.Label();
            this.pnlTrades = new System.Windows.Forms.Panel();
            this.lblTradesCaption = new System.Windows.Forms.Label();
            this.lblTrades = new System.Windows.Forms.Label();
            this.pnlToApprove = new System.Windows.Forms.Panel();
            this.lblToApproveCaption = new System.Windows.Forms.Label();
            this.lblToApprove = new System.Windows.Forms.Label();
            this.pnlWaitingSeller = new System.Windows.Forms.Panel();
            this.lblWaitingSellerCaption = new System.Windows.Forms.Label();
            this.lblWaitingSeller = new System.Windows.Forms.Label();
            this.pnlDeposits = new System.Windows.Forms.Panel();
            this.lblDepositsCaption = new System.Windows.Forms.Label();
            this.lblDeposits = new System.Windows.Forms.Label();
            this.pnlTraders = new System.Windows.Forms.Panel();
            this.lblTradersCaption = new System.Windows.Forms.Label();
            this.lblTraders = new System.Windows.Forms.Label();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.dgvRecent = new EdgeTrade.Controls.ThemedGrid();
            this.colRecentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentBuyer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentSeller = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentPriceCurrency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecentCreated = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle5.Format = "dd MMM yyyy  HH:mm";
            this.pnlHeader.SuspendLayout();
            this.pnlVolume.SuspendLayout();
            this.pnlFees.SuspendLayout();
            this.pnlEscrow.SuspendLayout();
            this.pnlTrades.SuspendLayout();
            this.pnlToApprove.SuspendLayout();
            this.pnlWaitingSeller.SuspendLayout();
            this.pnlDeposits.SuspendLayout();
            this.pnlTraders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.btnRefresh);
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
            this.lblTitle.Text = "Platform overview";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "Live totals for the whole platform. Money is shown in BDT.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnRefresh.Location = new System.Drawing.Point(864, 22);
            this.btnRefresh.Size = new System.Drawing.Size(110, 40);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // pnlVolume
            // 
            this.pnlVolume.Controls.Add(this.lblVolumeCaption);
            this.pnlVolume.Controls.Add(this.lblVolume);
            this.pnlVolume.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlVolume.Location = new System.Drawing.Point(0, 100);
            this.pnlVolume.Size = new System.Drawing.Size(236, 84);
            this.pnlVolume.Name = "pnlVolume";
            // 
            // lblVolumeCaption
            // 
            this.lblVolumeCaption.AutoSize = true;
            this.lblVolumeCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolumeCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblVolumeCaption.Location = new System.Drawing.Point(16, 14);
            this.lblVolumeCaption.Text = "COMPLETED VOLUME";
            this.lblVolumeCaption.Name = "lblVolumeCaption";
            // 
            // lblVolume
            // 
            this.lblVolume.AutoSize = true;
            this.lblVolume.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolume.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.lblVolume.Location = new System.Drawing.Point(16, 36);
            this.lblVolume.Text = "0.00";
            this.lblVolume.Name = "lblVolume";
            // 
            // pnlFees
            // 
            this.pnlFees.Controls.Add(this.lblFeesCaption);
            this.pnlFees.Controls.Add(this.lblFees);
            this.pnlFees.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlFees.Location = new System.Drawing.Point(252, 100);
            this.pnlFees.Size = new System.Drawing.Size(236, 84);
            this.pnlFees.Name = "pnlFees";
            // 
            // lblFeesCaption
            // 
            this.lblFeesCaption.AutoSize = true;
            this.lblFeesCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeesCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblFeesCaption.Location = new System.Drawing.Point(16, 14);
            this.lblFeesCaption.Text = "FEES EARNED";
            this.lblFeesCaption.Name = "lblFeesCaption";
            // 
            // lblFees
            // 
            this.lblFees.AutoSize = true;
            this.lblFees.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFees.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.lblFees.Location = new System.Drawing.Point(16, 36);
            this.lblFees.Text = "0.00";
            this.lblFees.Name = "lblFees";
            // 
            // pnlEscrow
            // 
            this.pnlEscrow.Controls.Add(this.lblEscrowCaption);
            this.pnlEscrow.Controls.Add(this.lblEscrow);
            this.pnlEscrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlEscrow.Location = new System.Drawing.Point(504, 100);
            this.pnlEscrow.Size = new System.Drawing.Size(236, 84);
            this.pnlEscrow.Name = "pnlEscrow";
            // 
            // lblEscrowCaption
            // 
            this.lblEscrowCaption.AutoSize = true;
            this.lblEscrowCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscrowCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblEscrowCaption.Location = new System.Drawing.Point(16, 14);
            this.lblEscrowCaption.Text = "HELD IN ESCROW";
            this.lblEscrowCaption.Name = "lblEscrowCaption";
            // 
            // lblEscrow
            // 
            this.lblEscrow.AutoSize = true;
            this.lblEscrow.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEscrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblEscrow.Location = new System.Drawing.Point(16, 36);
            this.lblEscrow.Text = "0.00";
            this.lblEscrow.Name = "lblEscrow";
            // 
            // pnlTrades
            // 
            this.pnlTrades.Controls.Add(this.lblTradesCaption);
            this.pnlTrades.Controls.Add(this.lblTrades);
            this.pnlTrades.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlTrades.Location = new System.Drawing.Point(756, 100);
            this.pnlTrades.Size = new System.Drawing.Size(236, 84);
            this.pnlTrades.Name = "pnlTrades";
            // 
            // lblTradesCaption
            // 
            this.lblTradesCaption.AutoSize = true;
            this.lblTradesCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTradesCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblTradesCaption.Location = new System.Drawing.Point(16, 14);
            this.lblTradesCaption.Text = "COMPLETED TRADES";
            this.lblTradesCaption.Name = "lblTradesCaption";
            // 
            // lblTrades
            // 
            this.lblTrades.AutoSize = true;
            this.lblTrades.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTrades.Location = new System.Drawing.Point(16, 36);
            this.lblTrades.Text = "0.00";
            this.lblTrades.Name = "lblTrades";
            // 
            // pnlToApprove
            // 
            this.pnlToApprove.Controls.Add(this.lblToApproveCaption);
            this.pnlToApprove.Controls.Add(this.lblToApprove);
            this.pnlToApprove.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlToApprove.Location = new System.Drawing.Point(0, 200);
            this.pnlToApprove.Size = new System.Drawing.Size(236, 84);
            this.pnlToApprove.Name = "pnlToApprove";
            // 
            // lblToApproveCaption
            // 
            this.lblToApproveCaption.AutoSize = true;
            this.lblToApproveCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToApproveCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblToApproveCaption.Location = new System.Drawing.Point(16, 14);
            this.lblToApproveCaption.Text = "TRADES TO APPROVE";
            this.lblToApproveCaption.Name = "lblToApproveCaption";
            // 
            // lblToApprove
            // 
            this.lblToApprove.AutoSize = true;
            this.lblToApprove.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToApprove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblToApprove.Location = new System.Drawing.Point(16, 36);
            this.lblToApprove.Text = "0.00";
            this.lblToApprove.Name = "lblToApprove";
            // 
            // pnlWaitingSeller
            // 
            this.pnlWaitingSeller.Controls.Add(this.lblWaitingSellerCaption);
            this.pnlWaitingSeller.Controls.Add(this.lblWaitingSeller);
            this.pnlWaitingSeller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlWaitingSeller.Location = new System.Drawing.Point(252, 200);
            this.pnlWaitingSeller.Size = new System.Drawing.Size(236, 84);
            this.pnlWaitingSeller.Name = "pnlWaitingSeller";
            // 
            // lblWaitingSellerCaption
            // 
            this.lblWaitingSellerCaption.AutoSize = true;
            this.lblWaitingSellerCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaitingSellerCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblWaitingSellerCaption.Location = new System.Drawing.Point(16, 14);
            this.lblWaitingSellerCaption.Text = "WAITING FOR SELLER";
            this.lblWaitingSellerCaption.Name = "lblWaitingSellerCaption";
            // 
            // lblWaitingSeller
            // 
            this.lblWaitingSeller.AutoSize = true;
            this.lblWaitingSeller.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaitingSeller.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblWaitingSeller.Location = new System.Drawing.Point(16, 36);
            this.lblWaitingSeller.Text = "0.00";
            this.lblWaitingSeller.Name = "lblWaitingSeller";
            // 
            // pnlDeposits
            // 
            this.pnlDeposits.Controls.Add(this.lblDepositsCaption);
            this.pnlDeposits.Controls.Add(this.lblDeposits);
            this.pnlDeposits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlDeposits.Location = new System.Drawing.Point(504, 200);
            this.pnlDeposits.Size = new System.Drawing.Size(236, 84);
            this.pnlDeposits.Name = "pnlDeposits";
            // 
            // lblDepositsCaption
            // 
            this.lblDepositsCaption.AutoSize = true;
            this.lblDepositsCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepositsCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblDepositsCaption.Location = new System.Drawing.Point(16, 14);
            this.lblDepositsCaption.Text = "DEPOSITS TO APPROVE";
            this.lblDepositsCaption.Name = "lblDepositsCaption";
            // 
            // lblDeposits
            // 
            this.lblDeposits.AutoSize = true;
            this.lblDeposits.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeposits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblDeposits.Location = new System.Drawing.Point(16, 36);
            this.lblDeposits.Text = "0.00";
            this.lblDeposits.Name = "lblDeposits";
            // 
            // pnlTraders
            // 
            this.pnlTraders.Controls.Add(this.lblTradersCaption);
            this.pnlTraders.Controls.Add(this.lblTraders);
            this.pnlTraders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlTraders.Location = new System.Drawing.Point(756, 200);
            this.pnlTraders.Size = new System.Drawing.Size(236, 84);
            this.pnlTraders.Name = "pnlTraders";
            // 
            // lblTradersCaption
            // 
            this.lblTradersCaption.AutoSize = true;
            this.lblTradersCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTradersCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblTradersCaption.Location = new System.Drawing.Point(16, 14);
            this.lblTradersCaption.Text = "TRADERS (FROZEN)";
            this.lblTradersCaption.Name = "lblTradersCaption";
            // 
            // lblTraders
            // 
            this.lblTraders.AutoSize = true;
            this.lblTraders.Font = new System.Drawing.Font("Bahnschrift SemiBold", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTraders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTraders.Location = new System.Drawing.Point(16, 36);
            this.lblTraders.Text = "0.00";
            this.lblTraders.Name = "lblTraders";
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.AutoSize = true;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblRecentTitle.Location = new System.Drawing.Point(2, 306);
            this.lblRecentTitle.Text = "Recent trades";
            this.lblRecentTitle.Name = "lblRecentTitle";
            // 
            // dgvRecent
            // 
            this.dgvRecent.AllowUserToAddRows = false;
            this.dgvRecent.AllowUserToDeleteRows = false;
            this.dgvRecent.AllowUserToResizeRows = false;
            this.dgvRecent.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvRecent.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecent.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvRecent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecent.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRecent.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRecent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecent.ColumnHeadersHeight = 40;
            this.dgvRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRecent.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colRecentId,
                this.colRecentBuyer,
                this.colRecentSeller,
                this.colRecentCurrency,
                this.colRecentQuantity,
                this.colRecentTotal,
                this.colRecentPriceCurrency,
                this.colRecentStatus,
                this.colRecentCreated});
            this.dgvRecent.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRecent.EnableHeadersVisualStyles = false;
            this.dgvRecent.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvRecent.Location = new System.Drawing.Point(0, 338);
            this.dgvRecent.MultiSelect = false;
            this.dgvRecent.ReadOnly = true;
            this.dgvRecent.RowHeadersVisible = false;
            this.dgvRecent.RowTemplate.Height = 44;
            this.dgvRecent.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecent.Size = new System.Drawing.Size(992, 402);
            this.dgvRecent.TabIndex = 1;
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRecent_CellFormatting);
            // 
            // colRecentId
            // 
            this.colRecentId.DataPropertyName = "TradeId";
            this.colRecentId.FillWeight = 60F;
            this.colRecentId.HeaderText = "TRADE #";
            this.colRecentId.Name = "colRecentId";
            this.colRecentId.ReadOnly = true;
            // 
            // colRecentBuyer
            // 
            this.colRecentBuyer.DataPropertyName = "Buyer";
            this.colRecentBuyer.FillWeight = 90F;
            this.colRecentBuyer.HeaderText = "BUYER";
            this.colRecentBuyer.Name = "colRecentBuyer";
            this.colRecentBuyer.ReadOnly = true;
            // 
            // colRecentSeller
            // 
            this.colRecentSeller.DataPropertyName = "Seller";
            this.colRecentSeller.FillWeight = 90F;
            this.colRecentSeller.HeaderText = "SELLER";
            this.colRecentSeller.Name = "colRecentSeller";
            this.colRecentSeller.ReadOnly = true;
            // 
            // colRecentCurrency
            // 
            this.colRecentCurrency.DataPropertyName = "Currency";
            this.colRecentCurrency.FillWeight = 70F;
            this.colRecentCurrency.HeaderText = "CURRENCY";
            this.colRecentCurrency.Name = "colRecentCurrency";
            this.colRecentCurrency.ReadOnly = true;
            // 
            // colRecentQuantity
            // 
            this.colRecentQuantity.DataPropertyName = "Quantity";
            this.colRecentQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            this.colRecentQuantity.FillWeight = 80F;
            this.colRecentQuantity.HeaderText = "QUANTITY";
            this.colRecentQuantity.Name = "colRecentQuantity";
            this.colRecentQuantity.ReadOnly = true;
            // 
            // colRecentTotal
            // 
            this.colRecentTotal.DataPropertyName = "Total";
            this.colRecentTotal.DefaultCellStyle = dataGridViewCellStyle4;
            this.colRecentTotal.FillWeight = 90F;
            this.colRecentTotal.HeaderText = "TOTAL";
            this.colRecentTotal.Name = "colRecentTotal";
            this.colRecentTotal.ReadOnly = true;
            // 
            // colRecentPriceCurrency
            // 
            this.colRecentPriceCurrency.DataPropertyName = "PriceCurrency";
            this.colRecentPriceCurrency.FillWeight = 45F;
            this.colRecentPriceCurrency.HeaderText = "";
            this.colRecentPriceCurrency.Name = "colRecentPriceCurrency";
            this.colRecentPriceCurrency.ReadOnly = true;
            // 
            // colRecentStatus
            // 
            this.colRecentStatus.DataPropertyName = "Status";
            this.colRecentStatus.FillWeight = 100F;
            this.colRecentStatus.HeaderText = "STATUS";
            this.colRecentStatus.Name = "colRecentStatus";
            this.colRecentStatus.ReadOnly = true;
            // 
            // colRecentCreated
            // 
            this.colRecentCreated.DataPropertyName = "CreatedAt";
            this.colRecentCreated.DefaultCellStyle = dataGridViewCellStyle5;
            this.colRecentCreated.FillWeight = 120F;
            this.colRecentCreated.HeaderText = "OPENED";
            this.colRecentCreated.Name = "colRecentCreated";
            this.colRecentCreated.ReadOnly = true;
            // 
            // DashboardPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlVolume);
            this.Controls.Add(this.pnlFees);
            this.Controls.Add(this.pnlEscrow);
            this.Controls.Add(this.pnlTrades);
            this.Controls.Add(this.pnlToApprove);
            this.Controls.Add(this.pnlWaitingSeller);
            this.Controls.Add(this.pnlDeposits);
            this.Controls.Add(this.pnlTraders);
            this.Controls.Add(this.lblRecentTitle);
            this.Controls.Add(this.dgvRecent);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "DashboardPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.DashboardPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlVolume.ResumeLayout(false);
            this.pnlVolume.PerformLayout();
            this.pnlFees.ResumeLayout(false);
            this.pnlFees.PerformLayout();
            this.pnlEscrow.ResumeLayout(false);
            this.pnlEscrow.PerformLayout();
            this.pnlTrades.ResumeLayout(false);
            this.pnlTrades.PerformLayout();
            this.pnlToApprove.ResumeLayout(false);
            this.pnlToApprove.PerformLayout();
            this.pnlWaitingSeller.ResumeLayout(false);
            this.pnlWaitingSeller.PerformLayout();
            this.pnlDeposits.ResumeLayout(false);
            this.pnlDeposits.PerformLayout();
            this.pnlTraders.ResumeLayout(false);
            this.pnlTraders.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlVolume;
        private System.Windows.Forms.Label lblVolumeCaption;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.Panel pnlFees;
        private System.Windows.Forms.Label lblFeesCaption;
        private System.Windows.Forms.Label lblFees;
        private System.Windows.Forms.Panel pnlEscrow;
        private System.Windows.Forms.Label lblEscrowCaption;
        private System.Windows.Forms.Label lblEscrow;
        private System.Windows.Forms.Panel pnlTrades;
        private System.Windows.Forms.Label lblTradesCaption;
        private System.Windows.Forms.Label lblTrades;
        private System.Windows.Forms.Panel pnlToApprove;
        private System.Windows.Forms.Label lblToApproveCaption;
        private System.Windows.Forms.Label lblToApprove;
        private System.Windows.Forms.Panel pnlWaitingSeller;
        private System.Windows.Forms.Label lblWaitingSellerCaption;
        private System.Windows.Forms.Label lblWaitingSeller;
        private System.Windows.Forms.Panel pnlDeposits;
        private System.Windows.Forms.Label lblDepositsCaption;
        private System.Windows.Forms.Label lblDeposits;
        private System.Windows.Forms.Panel pnlTraders;
        private System.Windows.Forms.Label lblTradersCaption;
        private System.Windows.Forms.Label lblTraders;
        private System.Windows.Forms.Label lblRecentTitle;
        private EdgeTrade.Controls.ThemedGrid dgvRecent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentBuyer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentSeller;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentPriceCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecentCreated;
    }
}
