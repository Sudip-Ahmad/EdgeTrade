namespace EdgeTrade.Forms
{
    partial class LoginForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSignIn = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblWelcomeSub = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnSignIn = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.lblNewUser = new System.Windows.Forms.Label();
            this.lnkCreateAccount = new System.Windows.Forms.LinkLabel();
            this.pnlHero = new EdgeTrade.Controls.GradientPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblBrandTagline = new System.Windows.Forms.Label();
            this.lblHeadline = new System.Windows.Forms.Label();
            this.lblHeadline2 = new System.Windows.Forms.Label();
            this.lblPitch = new System.Windows.Forms.Label();
            this.pnlRates = new System.Windows.Forms.Panel();
            this.lblRatesTitle = new System.Windows.Forms.Label();
            this.lblRatesStatus = new System.Windows.Forms.Label();
            this.dgvRates = new EdgeTrade.Controls.ThemedGrid();
            this.colRateCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRateName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRateValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlSignIn.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlHero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSignIn
            // 
            this.pnlSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.pnlSignIn.Controls.Add(this.pnlCard);
            this.pnlSignIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSignIn.Location = new System.Drawing.Point(900, 0);
            this.pnlSignIn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSignIn.Name = "pnlSignIn";
            this.pnlSignIn.Size = new System.Drawing.Size(750, 1020);
            this.pnlSignIn.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlCard.Controls.Add(this.lblWelcome);
            this.pnlCard.Controls.Add(this.lblWelcomeSub);
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.chkShowPassword);
            this.pnlCard.Controls.Add(this.btnSignIn);
            this.pnlCard.Controls.Add(this.lblError);
            this.pnlCard.Controls.Add(this.lblNewUser);
            this.pnlCard.Controls.Add(this.lnkCreateAccount);
            this.pnlCard.Location = new System.Drawing.Point(75, 180);
            this.pnlCard.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(600, 645);
            this.pnlCard.TabIndex = 0;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblWelcome.Location = new System.Drawing.Point(45, 42);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(258, 48);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome back";
            // 
            // lblWelcomeSub
            // 
            this.lblWelcomeSub.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcomeSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblWelcomeSub.Location = new System.Drawing.Point(48, 108);
            this.lblWelcomeSub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWelcomeSub.Name = "lblWelcomeSub";
            this.lblWelcomeSub.Size = new System.Drawing.Size(510, 60);
            this.lblWelcomeSub.TabIndex = 1;
            this.lblWelcomeSub.Text = "Sign in to trade, manage your wallets and track live rates.";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblUsername.Location = new System.Drawing.Point(48, 186);
            this.lblUsername.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(94, 24);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtUsername.Location = new System.Drawing.Point(48, 219);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(503, 37);
            this.txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblPassword.Location = new System.Drawing.Point(48, 285);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(88, 24);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtPassword.Location = new System.Drawing.Point(48, 318);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(503, 37);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.txtPassword_TextChanged);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.chkShowPassword.Location = new System.Drawing.Point(48, 372);
            this.chkShowPassword.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(162, 28);
            this.chkShowPassword.TabIndex = 3;
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // btnSignIn
            // 
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(120)))), ((int)(((byte)(255)))));
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnSignIn.Location = new System.Drawing.Point(48, 426);
            this.btnSignIn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(504, 69);
            this.btnSignIn.TabIndex = 4;
            this.btnSignIn.Text = "Sign in";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.lblError.Location = new System.Drawing.Point(48, 507);
            this.lblError.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(504, 54);
            this.lblError.TabIndex = 5;
            // 
            // lblNewUser
            // 
            this.lblNewUser.AutoSize = true;
            this.lblNewUser.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblNewUser.Location = new System.Drawing.Point(48, 576);
            this.lblNewUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNewUser.Name = "lblNewUser";
            this.lblNewUser.Size = new System.Drawing.Size(180, 27);
            this.lblNewUser.TabIndex = 6;
            this.lblNewUser.Text = "New to EdgeTrade?";
            // 
            // lnkCreateAccount
            // 
            this.lnkCreateAccount.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.lnkCreateAccount.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkCreateAccount.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkCreateAccount.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.lnkCreateAccount.Location = new System.Drawing.Point(315, 576);
            this.lnkCreateAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lnkCreateAccount.Name = "lnkCreateAccount";
            this.lnkCreateAccount.Size = new System.Drawing.Size(237, 30);
            this.lnkCreateAccount.TabIndex = 5;
            this.lnkCreateAccount.TabStop = true;
            this.lnkCreateAccount.Text = "Create an account";
            this.lnkCreateAccount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lnkCreateAccount.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkCreateAccount_LinkClicked);
            // 
            // pnlHero
            // 
            this.pnlHero.Angle = 60F;
            this.pnlHero.Controls.Add(this.picLogo);
            this.pnlHero.Controls.Add(this.lblBrand);
            this.pnlHero.Controls.Add(this.lblBrandTagline);
            this.pnlHero.Controls.Add(this.lblHeadline);
            this.pnlHero.Controls.Add(this.lblHeadline2);
            this.pnlHero.Controls.Add(this.lblPitch);
            this.pnlHero.Controls.Add(this.pnlRates);
            this.pnlHero.Controls.Add(this.lblFooter);
            this.pnlHero.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlHero.EndColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.pnlHero.Location = new System.Drawing.Point(0, 0);
            this.pnlHero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHero.Name = "pnlHero";
            this.pnlHero.ShowGlow = true;
            this.pnlHero.Size = new System.Drawing.Size(900, 1020);
            this.pnlHero.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(14)))), ((int)(((byte)(70)))));
            this.pnlHero.TabIndex = 1;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.picLogo.Image = global::EdgeTrade.Properties.Resources.Logo;
            this.picLogo.Location = new System.Drawing.Point(72, 66);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picLogo.Name = "picLogo";
            this.picLogo.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.picLogo.Size = new System.Drawing.Size(96, 96);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.BackColor = System.Drawing.Color.Transparent;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(186, 69);
            this.lblBrand.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(211, 53);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "EdgeTrade";
            // 
            // lblBrandTagline
            // 
            this.lblBrandTagline.AutoSize = true;
            this.lblBrandTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblBrandTagline.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrandTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.lblBrandTagline.Location = new System.Drawing.Point(190, 126);
            this.lblBrandTagline.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandTagline.Name = "lblBrandTagline";
            this.lblBrandTagline.Size = new System.Drawing.Size(329, 27);
            this.lblBrandTagline.TabIndex = 2;
            this.lblBrandTagline.Text = "P2P multi-currency escrow exchange";
            // 
            // lblHeadline
            // 
            this.lblHeadline.AutoSize = true;
            this.lblHeadline.BackColor = System.Drawing.Color.Transparent;
            this.lblHeadline.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblHeadline.Location = new System.Drawing.Point(66, 219);
            this.lblHeadline.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeadline.Name = "lblHeadline";
            this.lblHeadline.Size = new System.Drawing.Size(628, 56);
            this.lblHeadline.TabIndex = 3;
            this.lblHeadline.Text = "Trade global currencies directly,";
            // 
            // lblHeadline2
            // 
            this.lblHeadline2.AutoSize = true;
            this.lblHeadline2.BackColor = System.Drawing.Color.Transparent;
            this.lblHeadline2.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 21F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeadline2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(73)))), ((int)(((byte)(255)))));
            this.lblHeadline2.Location = new System.Drawing.Point(66, 279);
            this.lblHeadline2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeadline2.Name = "lblHeadline2";
            this.lblHeadline2.Size = new System.Drawing.Size(475, 56);
            this.lblHeadline2.TabIndex = 4;
            this.lblHeadline2.Text = "with escrow protection.";
            // 
            // lblPitch
            // 
            this.lblPitch.BackColor = System.Drawing.Color.Transparent;
            this.lblPitch.Font = new System.Drawing.Font("Segoe UI Variable Text", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPitch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblPitch.Location = new System.Drawing.Point(72, 360);
            this.lblPitch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPitch.Name = "lblPitch";
            this.lblPitch.Size = new System.Drawing.Size(765, 75);
            this.lblPitch.TabIndex = 5;
            this.lblPitch.Text = "Set your own exchange rates within ±5% of the live interbank rate. Your money is " +
    "held safely in escrow until every trade is confirmed and approved.";
            // 
            // pnlRates
            // 
            this.pnlRates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlRates.Controls.Add(this.lblRatesTitle);
            this.pnlRates.Controls.Add(this.lblRatesStatus);
            this.pnlRates.Controls.Add(this.dgvRates);
            this.pnlRates.Location = new System.Drawing.Point(72, 459);
            this.pnlRates.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRates.Name = "pnlRates";
            this.pnlRates.Size = new System.Drawing.Size(756, 450);
            this.pnlRates.TabIndex = 6;
            // 
            // lblRatesTitle
            // 
            this.lblRatesTitle.AutoSize = true;
            this.lblRatesTitle.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblRatesTitle.Location = new System.Drawing.Point(24, 21);
            this.lblRatesTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRatesTitle.Name = "lblRatesTitle";
            this.lblRatesTitle.Size = new System.Drawing.Size(256, 28);
            this.lblRatesTitle.TabIndex = 0;
            this.lblRatesTitle.Text = "Live reference rates (BDT)";
            // 
            // lblRatesStatus
            // 
            this.lblRatesStatus.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.lblRatesStatus.Location = new System.Drawing.Point(432, 24);
            this.lblRatesStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRatesStatus.Name = "lblRatesStatus";
            this.lblRatesStatus.Size = new System.Drawing.Size(300, 27);
            this.lblRatesStatus.TabIndex = 1;
            this.lblRatesStatus.Text = "Loading...";
            this.lblRatesStatus.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.dgvRates.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRates.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRates.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRates.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRates.ColumnHeadersHeight = 45;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRateCode,
            this.colRateName,
            this.colRateValue});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRates.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRates.EnableHeadersVisualStyles = false;
            this.dgvRates.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.dgvRates.Location = new System.Drawing.Point(24, 69);
            this.dgvRates.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvRates.MultiSelect = false;
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowHeadersWidth = 62;
            this.dgvRates.RowTemplate.Height = 39;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(708, 360);
            this.dgvRates.TabIndex = 0;
            // 
            // colRateCode
            // 
            this.colRateCode.DataPropertyName = "CurrencyCode";
            this.colRateCode.FillWeight = 60F;
            this.colRateCode.HeaderText = "CURRENCY";
            this.colRateCode.MinimumWidth = 8;
            this.colRateCode.Name = "colRateCode";
            this.colRateCode.ReadOnly = true;
            // 
            // colRateName
            // 
            this.colRateName.DataPropertyName = "CurrencyName";
            this.colRateName.FillWeight = 120F;
            this.colRateName.HeaderText = "NAME";
            this.colRateName.MinimumWidth = 8;
            this.colRateName.Name = "colRateName";
            this.colRateName.ReadOnly = true;
            // 
            // colRateValue
            // 
            this.colRateValue.DataPropertyName = "RateToBdt";
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Format = "N4";
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.colRateValue.DefaultCellStyle = dataGridViewCellStyle2;
            this.colRateValue.FillWeight = 80F;
            this.colRateValue.HeaderText = "1 UNIT IN BDT";
            this.colRateValue.MinimumWidth = 8;
            this.colRateValue.Name = "colRateValue";
            this.colRateValue.ReadOnly = true;
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.BackColor = System.Drawing.Color.Transparent;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI Variable Text", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblFooter.Location = new System.Drawing.Point(72, 933);
            this.lblFooter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(505, 22);
            this.lblFooter.TabIndex = 7;
            this.lblFooter.Text = "8 currencies  ·  Rates by open.er-api.com  ·  Escrow-settled trades";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1650, 1020);
            this.Controls.Add(this.pnlSignIn);
            this.Controls.Add(this.pnlHero);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::EdgeTrade.Properties.Resources.AppIcon;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EdgeTrade - Sign in";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            this.pnlSignIn.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlHero.ResumeLayout(false);
            this.pnlHero.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlRates.ResumeLayout(false);
            this.pnlRates.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSignIn;
        private EdgeTrade.Controls.GradientPanel pnlHero;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandTagline;
        private System.Windows.Forms.Label lblHeadline;
        private System.Windows.Forms.Label lblHeadline2;
        private System.Windows.Forms.Label lblPitch;
        private System.Windows.Forms.Panel pnlRates;
        private System.Windows.Forms.Label lblRatesTitle;
        private System.Windows.Forms.Label lblRatesStatus;
        private EdgeTrade.Controls.ThemedGrid dgvRates;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblWelcomeSub;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblNewUser;
        private System.Windows.Forms.LinkLabel lnkCreateAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateValue;
    }
}
