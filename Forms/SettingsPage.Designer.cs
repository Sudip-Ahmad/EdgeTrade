namespace EdgeTrade.Forms
{
    partial class SettingsPage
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
            this.pnlHeader = new EdgeTrade.Controls.GradientPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.lblProfileTitle = new System.Windows.Forms.Label();
            this.lblNameCaption = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblUsernameCaption = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblEmailCaption = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblRoleCaption = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.pnlPricing = new System.Windows.Forms.Panel();
            this.lblPricingTitle = new System.Windows.Forms.Label();
            this.lblPricingHelp = new System.Windows.Forms.Label();
            this.cboBaseCurrency = new System.Windows.Forms.ComboBox();
            this.btnUseThisCurrency = new System.Windows.Forms.Button();
            this.pnlPassword = new System.Windows.Forms.Panel();
            this.lblPasswordTitle = new System.Windows.Forms.Label();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.pnlBkash = new System.Windows.Forms.Panel();
            this.lblBkashTitle = new System.Windows.Forms.Label();
            this.lblBkashHelp = new System.Windows.Forms.Label();
            this.txtBkashNumber = new System.Windows.Forms.TextBox();
            this.btnSaveBkashNumber = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlProfile.SuspendLayout();
            this.pnlPricing.SuspendLayout();
            this.pnlPassword.SuspendLayout();
            this.pnlBkash.SuspendLayout();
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
            this.lblTitle.Text = "Settings";
            this.lblTitle.Name = "lblTitle";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblSubtitle.Location = new System.Drawing.Point(20, 52);
            this.lblSubtitle.Text = "Your profile, the currency the marketplace is priced in, your bKash number and your password.";
            this.lblSubtitle.Name = "lblSubtitle";
            // 
            // pnlProfile
            // 
            this.pnlProfile.Controls.Add(this.lblProfileTitle);
            this.pnlProfile.Controls.Add(this.lblNameCaption);
            this.pnlProfile.Controls.Add(this.lblName);
            this.pnlProfile.Controls.Add(this.lblUsernameCaption);
            this.pnlProfile.Controls.Add(this.lblUsername);
            this.pnlProfile.Controls.Add(this.lblEmailCaption);
            this.pnlProfile.Controls.Add(this.lblEmail);
            this.pnlProfile.Controls.Add(this.lblRoleCaption);
            this.pnlProfile.Controls.Add(this.lblRole);
            this.pnlProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlProfile.Location = new System.Drawing.Point(0, 100);
            this.pnlProfile.Size = new System.Drawing.Size(488, 236);
            this.pnlProfile.Name = "pnlProfile";
            // 
            // lblProfileTitle
            // 
            this.lblProfileTitle.AutoSize = true;
            this.lblProfileTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblProfileTitle.Location = new System.Drawing.Point(20, 16);
            this.lblProfileTitle.Text = "Profile";
            this.lblProfileTitle.Name = "lblProfileTitle";
            // 
            // lblNameCaption
            // 
            this.lblNameCaption.AutoSize = true;
            this.lblNameCaption.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblNameCaption.Location = new System.Drawing.Point(20, 58);
            this.lblNameCaption.Text = "Full name";
            this.lblNameCaption.Name = "lblNameCaption";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblName.Location = new System.Drawing.Point(150, 58);
            this.lblName.Text = "-";
            this.lblName.Name = "lblName";
            // 
            // lblUsernameCaption
            // 
            this.lblUsernameCaption.AutoSize = true;
            this.lblUsernameCaption.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsernameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblUsernameCaption.Location = new System.Drawing.Point(20, 98);
            this.lblUsernameCaption.Text = "Username";
            this.lblUsernameCaption.Name = "lblUsernameCaption";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblUsername.Location = new System.Drawing.Point(150, 98);
            this.lblUsername.Text = "-";
            this.lblUsername.Name = "lblUsername";
            // 
            // lblEmailCaption
            // 
            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblEmailCaption.Location = new System.Drawing.Point(20, 138);
            this.lblEmailCaption.Text = "Email";
            this.lblEmailCaption.Name = "lblEmailCaption";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblEmail.Location = new System.Drawing.Point(150, 138);
            this.lblEmail.Text = "-";
            this.lblEmail.Name = "lblEmail";
            // 
            // lblRoleCaption
            // 
            this.lblRoleCaption.AutoSize = true;
            this.lblRoleCaption.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoleCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblRoleCaption.Location = new System.Drawing.Point(20, 178);
            this.lblRoleCaption.Text = "Account";
            this.lblRoleCaption.Name = "lblRoleCaption";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblRole.Location = new System.Drawing.Point(150, 178);
            this.lblRole.Text = "-";
            this.lblRole.Name = "lblRole";
            // 
            // pnlPricing
            // 
            this.pnlPricing.Controls.Add(this.lblPricingTitle);
            this.pnlPricing.Controls.Add(this.lblPricingHelp);
            this.pnlPricing.Controls.Add(this.cboBaseCurrency);
            this.pnlPricing.Controls.Add(this.btnUseThisCurrency);
            this.pnlPricing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlPricing.Location = new System.Drawing.Point(504, 100);
            this.pnlPricing.Size = new System.Drawing.Size(488, 236);
            this.pnlPricing.Name = "pnlPricing";
            // 
            // lblPricingTitle
            // 
            this.lblPricingTitle.AutoSize = true;
            this.lblPricingTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPricingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblPricingTitle.Location = new System.Drawing.Point(20, 16);
            this.lblPricingTitle.Text = "Pricing currency";
            this.lblPricingTitle.Name = "lblPricingTitle";
            // 
            // lblPricingHelp
            // 
            this.lblPricingHelp.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPricingHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblPricingHelp.Location = new System.Drawing.Point(20, 50);
            this.lblPricingHelp.Size = new System.Drawing.Size(448, 44);
            this.lblPricingHelp.Text = "The marketplace shows ads priced in this currency, and your wallet totals are converted into it.";
            this.lblPricingHelp.Name = "lblPricingHelp";
            // 
            // cboBaseCurrency
            // 
            this.cboBaseCurrency.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.cboBaseCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaseCurrency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboBaseCurrency.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBaseCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cboBaseCurrency.FormattingEnabled = true;
            this.cboBaseCurrency.Location = new System.Drawing.Point(20, 110);
            this.cboBaseCurrency.Size = new System.Drawing.Size(200, 27);
            this.cboBaseCurrency.TabIndex = 0;
            this.cboBaseCurrency.Name = "cboBaseCurrency";
            // 
            // btnUseThisCurrency
            // 
            this.btnUseThisCurrency.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btnUseThisCurrency.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUseThisCurrency.FlatAppearance.BorderSize = 0;
            this.btnUseThisCurrency.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnUseThisCurrency.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseThisCurrency.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUseThisCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnUseThisCurrency.Location = new System.Drawing.Point(20, 160);
            this.btnUseThisCurrency.Size = new System.Drawing.Size(200, 40);
            this.btnUseThisCurrency.TabIndex = 1;
            this.btnUseThisCurrency.Text = "Use this currency";
            this.btnUseThisCurrency.UseVisualStyleBackColor = false;
            this.btnUseThisCurrency.Name = "btnUseThisCurrency";
            this.btnUseThisCurrency.Click += new System.EventHandler(this.btnUseThisCurrency_Click);
            // 
            // pnlPassword
            // 
            this.pnlPassword.Controls.Add(this.lblPasswordTitle);
            this.pnlPassword.Controls.Add(this.lblCurrentPassword);
            this.pnlPassword.Controls.Add(this.txtCurrentPassword);
            this.pnlPassword.Controls.Add(this.lblNewPassword);
            this.pnlPassword.Controls.Add(this.txtNewPassword);
            this.pnlPassword.Controls.Add(this.lblConfirmPassword);
            this.pnlPassword.Controls.Add(this.txtConfirmPassword);
            this.pnlPassword.Controls.Add(this.btnChangePassword);
            this.pnlPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlPassword.Location = new System.Drawing.Point(0, 352);
            this.pnlPassword.Size = new System.Drawing.Size(488, 300);
            this.pnlPassword.Name = "pnlPassword";
            // 
            // lblPasswordTitle
            // 
            this.lblPasswordTitle.AutoSize = true;
            this.lblPasswordTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblPasswordTitle.Location = new System.Drawing.Point(20, 16);
            this.lblPasswordTitle.Text = "Change password";
            this.lblPasswordTitle.Name = "lblPasswordTitle";
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblCurrentPassword.Location = new System.Drawing.Point(20, 52);
            this.lblCurrentPassword.Text = "Current password";
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtCurrentPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtCurrentPassword.Location = new System.Drawing.Point(20, 74);
            this.txtCurrentPassword.Size = new System.Drawing.Size(300, 27);
            this.txtCurrentPassword.TabIndex = 2;
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblNewPassword.Location = new System.Drawing.Point(20, 114);
            this.lblNewPassword.Text = "New password";
            this.lblNewPassword.Name = "lblNewPassword";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtNewPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtNewPassword.Location = new System.Drawing.Point(20, 136);
            this.txtNewPassword.Size = new System.Drawing.Size(300, 27);
            this.txtNewPassword.TabIndex = 3;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.Name = "txtNewPassword";
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(20, 176);
            this.lblConfirmPassword.Text = "Confirm new password";
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(20, 198);
            this.txtConfirmPassword.Size = new System.Drawing.Size(300, 27);
            this.txtConfirmPassword.TabIndex = 4;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnChangePassword.Location = new System.Drawing.Point(20, 240);
            this.btnChangePassword.Size = new System.Drawing.Size(200, 40);
            this.btnChangePassword.TabIndex = 5;
            this.btnChangePassword.Text = "Change password";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // pnlBkash
            // 
            this.pnlBkash.Controls.Add(this.lblBkashTitle);
            this.pnlBkash.Controls.Add(this.lblBkashHelp);
            this.pnlBkash.Controls.Add(this.txtBkashNumber);
            this.pnlBkash.Controls.Add(this.btnSaveBkashNumber);
            this.pnlBkash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlBkash.Location = new System.Drawing.Point(504, 352);
            this.pnlBkash.Size = new System.Drawing.Size(488, 300);
            this.pnlBkash.Name = "pnlBkash";
            // 
            // lblBkashTitle
            // 
            this.lblBkashTitle.AutoSize = true;
            this.lblBkashTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBkashTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblBkashTitle.Location = new System.Drawing.Point(20, 16);
            this.lblBkashTitle.Text = "bKash number";
            this.lblBkashTitle.Name = "lblBkashTitle";
            // 
            // lblBkashHelp
            // 
            this.lblBkashHelp.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBkashHelp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblBkashHelp.Location = new System.Drawing.Point(20, 50);
            this.lblBkashHelp.Size = new System.Drawing.Size(448, 44);
            this.lblBkashHelp.Text = "Buyers who pay by bKash send the money to this number. Leave it empty to accept wallet payments only.";
            this.lblBkashHelp.Name = "lblBkashHelp";
            // 
            // txtBkashNumber
            // 
            this.txtBkashNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtBkashNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBkashNumber.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBkashNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtBkashNumber.Location = new System.Drawing.Point(20, 110);
            this.txtBkashNumber.MaxLength = 14;
            this.txtBkashNumber.Size = new System.Drawing.Size(200, 27);
            this.txtBkashNumber.TabIndex = 6;
            this.txtBkashNumber.Name = "txtBkashNumber";
            // 
            // btnSaveBkashNumber
            // 
            this.btnSaveBkashNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btnSaveBkashNumber.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveBkashNumber.FlatAppearance.BorderSize = 0;
            this.btnSaveBkashNumber.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnSaveBkashNumber.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveBkashNumber.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveBkashNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnSaveBkashNumber.Location = new System.Drawing.Point(20, 160);
            this.btnSaveBkashNumber.Size = new System.Drawing.Size(200, 40);
            this.btnSaveBkashNumber.TabIndex = 7;
            this.btnSaveBkashNumber.Text = "Save bKash number";
            this.btnSaveBkashNumber.UseVisualStyleBackColor = false;
            this.btnSaveBkashNumber.Name = "btnSaveBkashNumber";
            this.btnSaveBkashNumber.Click += new System.EventHandler(this.btnSaveBkashNumber_Click);
            // 
            // SettingsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlProfile);
            this.Controls.Add(this.pnlPricing);
            this.Controls.Add(this.pnlPassword);
            this.Controls.Add(this.pnlBkash);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "SettingsPage";
            this.Size = new System.Drawing.Size(992, 740);
            this.Load += new System.EventHandler(this.SettingsPage_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlProfile.ResumeLayout(false);
            this.pnlProfile.PerformLayout();
            this.pnlPricing.ResumeLayout(false);
            this.pnlPricing.PerformLayout();
            this.pnlPassword.ResumeLayout(false);
            this.pnlPassword.PerformLayout();
            this.pnlBkash.ResumeLayout(false);
            this.pnlBkash.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private EdgeTrade.Controls.GradientPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.Label lblNameCaption;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblUsernameCaption;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblEmailCaption;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblRoleCaption;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Panel pnlPricing;
        private System.Windows.Forms.Label lblPricingTitle;
        private System.Windows.Forms.Label lblPricingHelp;
        private System.Windows.Forms.ComboBox cboBaseCurrency;
        private System.Windows.Forms.Button btnUseThisCurrency;
        private System.Windows.Forms.Panel pnlPassword;
        private System.Windows.Forms.Label lblPasswordTitle;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Panel pnlBkash;
        private System.Windows.Forms.Label lblBkashTitle;
        private System.Windows.Forms.Label lblBkashHelp;
        private System.Windows.Forms.TextBox txtBkashNumber;
        private System.Windows.Forms.Button btnSaveBkashNumber;
    }
}
