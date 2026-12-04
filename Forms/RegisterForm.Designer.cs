namespace EdgeTrade.Forms
{
    partial class RegisterForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblBaseCurrency = new System.Windows.Forms.Label();
            this.cmbBaseCurrency = new System.Windows.Forms.ComboBox();
            this.lblBaseHint = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 18);
            this.lblTitle.Size = new System.Drawing.Size(440, 36);
            this.lblTitle.Text = "Create your account";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblSubtitle.Location = new System.Drawing.Point(30, 56);
            this.lblSubtitle.Size = new System.Drawing.Size(440, 20);
            this.lblSubtitle.Text = "Join the EdgeTrade P2P FX marketplace as a trader.";
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblFullName.Location = new System.Drawing.Point(30, 92);
            this.lblFullName.Size = new System.Drawing.Size(60, 13);
            this.lblFullName.Text = "Full name";
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.TabIndex = 2;
            //
            // txtFullName
            //
            this.txtFullName.Location = new System.Drawing.Point(30, 110);
            this.txtFullName.Size = new System.Drawing.Size(440, 25);
            this.txtFullName.MaxLength = 100;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.TabIndex = 3;
            //
            // lblUsername
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblUsername.Location = new System.Drawing.Point(30, 148);
            this.lblUsername.Size = new System.Drawing.Size(60, 13);
            this.lblUsername.Text = "Username";
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.TabIndex = 4;
            //
            // txtUsername
            //
            this.txtUsername.Location = new System.Drawing.Point(30, 166);
            this.txtUsername.Size = new System.Drawing.Size(212, 25);
            this.txtUsername.MaxLength = 30;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.TabIndex = 5;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblEmail.Location = new System.Drawing.Point(258, 148);
            this.lblEmail.Size = new System.Drawing.Size(60, 13);
            this.lblEmail.Text = "Email";
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 6;
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(258, 166);
            this.txtEmail.Size = new System.Drawing.Size(212, 25);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.TabIndex = 7;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblPhone.Location = new System.Drawing.Point(30, 204);
            this.lblPhone.Size = new System.Drawing.Size(60, 13);
            this.lblPhone.Text = "Phone (optional)";
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 8;
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(30, 222);
            this.txtPhone.Size = new System.Drawing.Size(212, 25);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.TabIndex = 9;
            //
            // lblBaseCurrency
            //
            this.lblBaseCurrency.AutoSize = true;
            this.lblBaseCurrency.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblBaseCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblBaseCurrency.Location = new System.Drawing.Point(258, 204);
            this.lblBaseCurrency.Size = new System.Drawing.Size(60, 13);
            this.lblBaseCurrency.Text = "Base (pricing) currency";
            this.lblBaseCurrency.Name = "lblBaseCurrency";
            this.lblBaseCurrency.TabIndex = 10;
            //
            // cmbBaseCurrency
            //
            this.cmbBaseCurrency.Location = new System.Drawing.Point(258, 222);
            this.cmbBaseCurrency.Size = new System.Drawing.Size(212, 25);
            this.cmbBaseCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaseCurrency.SelectedIndexChanged += new System.EventHandler(this.cmbBaseCurrency_SelectedIndexChanged);
            this.cmbBaseCurrency.Name = "cmbBaseCurrency";
            this.cmbBaseCurrency.TabIndex = 11;
            //
            // lblBaseHint
            //
            this.lblBaseHint.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblBaseHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblBaseHint.Location = new System.Drawing.Point(30, 252);
            this.lblBaseHint.Size = new System.Drawing.Size(440, 32);
            this.lblBaseHint.Name = "lblBaseHint";
            this.lblBaseHint.TabIndex = 12;
            //
            // lblPassword
            //
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblPassword.Location = new System.Drawing.Point(30, 292);
            this.lblPassword.Size = new System.Drawing.Size(60, 13);
            this.lblPassword.Text = "Password";
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 13;
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(30, 310);
            this.txtPassword.Size = new System.Drawing.Size(212, 25);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.TabIndex = 14;
            //
            // lblConfirm
            //
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.lblConfirm.Location = new System.Drawing.Point(258, 292);
            this.lblConfirm.Size = new System.Drawing.Size(60, 13);
            this.lblConfirm.Text = "Confirm password";
            this.lblConfirm.Name = "lblConfirm";
            this.lblConfirm.TabIndex = 15;
            //
            // txtConfirm
            //
            this.txtConfirm.Location = new System.Drawing.Point(258, 310);
            this.txtConfirm.Size = new System.Drawing.Size(212, 25);
            this.txtConfirm.UseSystemPasswordChar = true;
            this.txtConfirm.Name = "txtConfirm";
            this.txtConfirm.TabIndex = 16;
            //
            // chkShowPassword
            //
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(96)))), ((int)(((byte)(169)))));
            this.chkShowPassword.Location = new System.Drawing.Point(30, 344);
            this.chkShowPassword.Size = new System.Drawing.Size(101, 17);
            this.chkShowPassword.Text = "Show passwords";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.TabIndex = 17;
            //
            // lblError
            //
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(70)))), ((int)(((byte)(93)))));
            this.lblError.Location = new System.Drawing.Point(30, 372);
            this.lblError.Size = new System.Drawing.Size(440, 36);
            this.lblError.Name = "lblError";
            this.lblError.TabIndex = 18;
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(30, 414);
            this.btnCancel.Size = new System.Drawing.Size(140, 40);
            this.btnCancel.Text = "Back to login";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 19;
            //
            // btnRegister
            //
            this.btnRegister.Location = new System.Drawing.Point(182, 414);
            this.btnRegister.Size = new System.Drawing.Size(288, 40);
            this.btnRegister.Text = "Create account";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.TabIndex = 20;
            //
            // RegisterForm
            //
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(0)))), ((int)(((byte)(41)))));
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(500, 478);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblBaseHint);
            this.Controls.Add(this.cmbBaseCurrency);
            this.Controls.Add(this.lblBaseCurrency);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EdgeTrade — Register";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblBaseCurrency;
        private System.Windows.Forms.ComboBox cmbBaseCurrency;
        private System.Windows.Forms.Label lblBaseHint;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRegister;
    }
}
