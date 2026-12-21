namespace EdgeTrade.Forms
{
    partial class UsersPage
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
            this.btnFreeze = new System.Windows.Forms.Button();
            this.btnUnfreeze = new System.Windows.Forms.Button();
            this.dgvUsers = new EdgeTrade.Controls.ThemedGrid();
            this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserBase = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserAds = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserJoined = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            dataGridViewCellStyle3.Format = "dd MMM yyyy";
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.btnFreeze);
            this.pnlHeader.Controls.Add(this.btnUnfreeze);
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
            this.lblTitle.Text = "Users";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "Freeze a trader to stop them signing in. Their ads are hidden from the marketplace while frozen.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // btnFreeze
            // 
            this.btnFreeze.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnFreeze.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.btnFreeze.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFreeze.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnFreeze.FlatAppearance.BorderSize = 1;
            this.btnFreeze.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(24)))), ((int)(((byte)(56)))));
            this.btnFreeze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFreeze.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFreeze.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.btnFreeze.Location = new System.Drawing.Point(864, 22);
            this.btnFreeze.Size = new System.Drawing.Size(110, 40);
            this.btnFreeze.TabIndex = 0;
            this.btnFreeze.Text = "Freeze";
            this.btnFreeze.UseVisualStyleBackColor = false;
            this.btnFreeze.Name = "btnFreeze";
            this.btnFreeze.Click += new System.EventHandler(this.btnFreeze_Click);
            // 
            // btnUnfreeze
            // 
            this.btnUnfreeze.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnUnfreeze.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnUnfreeze.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUnfreeze.FlatAppearance.BorderSize = 0;
            this.btnUnfreeze.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnUnfreeze.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnfreeze.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUnfreeze.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnUnfreeze.Location = new System.Drawing.Point(742, 22);
            this.btnUnfreeze.Size = new System.Drawing.Size(110, 40);
            this.btnUnfreeze.TabIndex = 1;
            this.btnUnfreeze.Text = "Unfreeze";
            this.btnUnfreeze.UseVisualStyleBackColor = false;
            this.btnUnfreeze.Name = "btnUnfreeze";
            this.btnUnfreeze.Click += new System.EventHandler(this.btnUnfreeze_Click);
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvUsers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvUsers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvUsers.ColumnHeadersHeight = 40;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colUserId,
                this.colUserFullName,
                this.colUserUsername,
                this.colUserEmail,
                this.colUserRole,
                this.colUserStatus,
                this.colUserBase,
                this.colUserAds,
                this.colUserJoined});
            this.dgvUsers.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvUsers.Location = new System.Drawing.Point(0, 100);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 44;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(992, 640);
            this.dgvUsers.TabIndex = 2;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvUsers_CellFormatting);
            // 
            // colUserId
            // 
            this.colUserId.DataPropertyName = "UserId";
            this.colUserId.FillWeight = 35F;
            this.colUserId.HeaderText = "#";
            this.colUserId.Name = "colUserId";
            this.colUserId.ReadOnly = true;
            // 
            // colUserFullName
            // 
            this.colUserFullName.DataPropertyName = "FullName";
            this.colUserFullName.FillWeight = 130F;
            this.colUserFullName.HeaderText = "NAME";
            this.colUserFullName.Name = "colUserFullName";
            this.colUserFullName.ReadOnly = true;
            // 
            // colUserUsername
            // 
            this.colUserUsername.DataPropertyName = "Username";
            this.colUserUsername.FillWeight = 90F;
            this.colUserUsername.HeaderText = "USERNAME";
            this.colUserUsername.Name = "colUserUsername";
            this.colUserUsername.ReadOnly = true;
            // 
            // colUserEmail
            // 
            this.colUserEmail.DataPropertyName = "Email";
            this.colUserEmail.FillWeight = 160F;
            this.colUserEmail.HeaderText = "EMAIL";
            this.colUserEmail.Name = "colUserEmail";
            this.colUserEmail.ReadOnly = true;
            // 
            // colUserRole
            // 
            this.colUserRole.DataPropertyName = "Role";
            this.colUserRole.FillWeight = 60F;
            this.colUserRole.HeaderText = "ROLE";
            this.colUserRole.Name = "colUserRole";
            this.colUserRole.ReadOnly = true;
            // 
            // colUserStatus
            // 
            this.colUserStatus.DataPropertyName = "Status";
            this.colUserStatus.FillWeight = 70F;
            this.colUserStatus.HeaderText = "STATUS";
            this.colUserStatus.Name = "colUserStatus";
            this.colUserStatus.ReadOnly = true;
            // 
            // colUserBase
            // 
            this.colUserBase.DataPropertyName = "BaseCurrency";
            this.colUserBase.FillWeight = 60F;
            this.colUserBase.HeaderText = "PRICING";
            this.colUserBase.Name = "colUserBase";
            this.colUserBase.ReadOnly = true;
            // 
            // colUserAds
            // 
            this.colUserAds.DataPropertyName = "OpenAds";
            this.colUserAds.FillWeight = 60F;
            this.colUserAds.HeaderText = "OPEN ADS";
            this.colUserAds.Name = "colUserAds";
            this.colUserAds.ReadOnly = true;
            // 
            // colUserJoined
            // 
            this.colUserJoined.DataPropertyName = "CreatedAt";
            this.colUserJoined.DefaultCellStyle = dataGridViewCellStyle3;
            this.colUserJoined.FillWeight = 100F;
            this.colUserJoined.HeaderText = "JOINED";
            this.colUserJoined.Name = "colUserJoined";
            this.colUserJoined.ReadOnly = true;
            // 
            // UsersPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.dgvUsers);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "UsersPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.UsersPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnFreeze;
        private System.Windows.Forms.Button btnUnfreeze;
        private EdgeTrade.Controls.ThemedGrid dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserBase;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserAds;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserJoined;
    }
}
