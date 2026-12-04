namespace EdgeTrade.Forms
{
    partial class TargetOrderModal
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
        /// <remarks>
        /// Static design-time preview (controls named "designer..."). At runtime
        /// DesignerPreview.Begin removes it and the real UI is built in code.
        /// </remarks>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.designer1 = new System.Windows.Forms.Panel();
            this.designer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.designer1.Location = new System.Drawing.Point(0, 0);
            this.designer1.Size = new System.Drawing.Size(520, 56);
            this.designer1.Name = "designer1";
            this.Controls.Add(this.designer1);
            this.designer2 = new System.Windows.Forms.Label();
            this.designer2.AutoSize = false;
            this.designer2.BackColor = System.Drawing.Color.Transparent;
            this.designer2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.designer2.Font = new System.Drawing.Font("Segoe Fluent Icons", 12F, System.Drawing.FontStyle.Regular);
            this.designer2.Location = new System.Drawing.Point(18, 0);
            this.designer2.Size = new System.Drawing.Size(24, 56);
            this.designer2.Text = "\uE7C1";
            this.designer2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.designer2.Name = "designer2";
            this.designer1.Controls.Add(this.designer2);
            this.designer3 = new System.Windows.Forms.Label();
            this.designer3.AutoSize = false;
            this.designer3.BackColor = System.Drawing.Color.Transparent;
            this.designer3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.designer3.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 11.5F, System.Drawing.FontStyle.Regular);
            this.designer3.Location = new System.Drawing.Point(48, 0);
            this.designer3.Size = new System.Drawing.Size(410, 56);
            this.designer3.Text = "New target-rate watcher";
            this.designer3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer3.Name = "designer3";
            this.designer1.Controls.Add(this.designer3);
            this.btnClose = new System.Windows.Forms.Label();
            this.btnClose.AutoSize = false;
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe Fluent Icons", 10F, System.Drawing.FontStyle.Regular);
            this.btnClose.Location = new System.Drawing.Point(472, 12);
            this.btnClose.Size = new System.Drawing.Size(36, 32);
            this.btnClose.Text = "\uE8BB";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.Name = "btnClose";
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnCancel_Click);
            this.designer1.Controls.Add(this.btnClose);
            this.designer5 = new System.Windows.Forms.Panel();
            this.designer5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.designer5.Location = new System.Drawing.Point(24, 76);
            this.designer5.Size = new System.Drawing.Size(472, 42);
            this.designer5.Name = "designer5";
            this.Controls.Add(this.designer5);
            this.designer6 = new System.Windows.Forms.Label();
            this.designer6.AutoSize = false;
            this.designer6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.designer6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.designer6.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 10F, System.Drawing.FontStyle.Regular);
            this.designer6.Location = new System.Drawing.Point(4, 4);
            this.designer6.Size = new System.Drawing.Size(232, 34);
            this.designer6.Text = "Buy when rate falls to";
            this.designer6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.designer6.Name = "designer6";
            this.designer5.Controls.Add(this.designer6);
            this.designer7 = new System.Windows.Forms.Label();
            this.designer7.AutoSize = false;
            this.designer7.BackColor = System.Drawing.Color.Transparent;
            this.designer7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.designer7.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 10F, System.Drawing.FontStyle.Regular);
            this.designer7.Location = new System.Drawing.Point(236, 4);
            this.designer7.Size = new System.Drawing.Size(232, 34);
            this.designer7.Text = "Sell when rate rises to";
            this.designer7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.designer7.Name = "designer7";
            this.designer5.Controls.Add(this.designer7);
            this.designer8 = new System.Windows.Forms.Label();
            this.designer8.AutoSize = false;
            this.designer8.BackColor = System.Drawing.Color.Transparent;
            this.designer8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(191)))), ((int)(((byte)(255)))));
            this.designer8.Font = new System.Drawing.Font("Cascadia Mono", 8.5F, System.Drawing.FontStyle.Regular);
            this.designer8.Location = new System.Drawing.Point(236, 134);
            this.designer8.Size = new System.Drawing.Size(260, 20);
            this.designer8.Text = "Live 1 GBP = 161.9191 BDT";
            this.designer8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.designer8.Name = "designer8";
            this.Controls.Add(this.designer8);
            this.designer9 = new System.Windows.Forms.Label();
            this.designer9.AutoSize = false;
            this.designer9.BackColor = System.Drawing.Color.Transparent;
            this.designer9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.designer9.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.75F, System.Drawing.FontStyle.Regular);
            this.designer9.Location = new System.Drawing.Point(24, 134);
            this.designer9.Size = new System.Drawing.Size(472, 20);
            this.designer9.Text = "Currency";
            this.designer9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer9.Name = "designer9";
            this.Controls.Add(this.designer9);
            this.designer10 = new System.Windows.Forms.Panel();
            this.designer10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.designer10.Location = new System.Drawing.Point(24, 160);
            this.designer10.Size = new System.Drawing.Size(472, 40);
            this.designer10.Name = "designer10";
            this.Controls.Add(this.designer10);
            this.designer11 = new System.Windows.Forms.Label();
            this.designer11.AutoSize = false;
            this.designer11.BackColor = System.Drawing.Color.Transparent;
            this.designer11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.designer11.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 10F, System.Drawing.FontStyle.Regular);
            this.designer11.Location = new System.Drawing.Point(12, 0);
            this.designer11.Size = new System.Drawing.Size(60, 40);
            this.designer11.Text = "GBP";
            this.designer11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer11.Name = "designer11";
            this.designer10.Controls.Add(this.designer11);
            this.designer12 = new System.Windows.Forms.Label();
            this.designer12.AutoSize = false;
            this.designer12.BackColor = System.Drawing.Color.Transparent;
            this.designer12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.designer12.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular);
            this.designer12.Location = new System.Drawing.Point(64, 0);
            this.designer12.Size = new System.Drawing.Size(372, 40);
            this.designer12.Text = "British Pound";
            this.designer12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer12.Name = "designer12";
            this.designer10.Controls.Add(this.designer12);
            this.designer13 = new System.Windows.Forms.Label();
            this.designer13.AutoSize = false;
            this.designer13.BackColor = System.Drawing.Color.Transparent;
            this.designer13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.designer13.Font = new System.Drawing.Font("Segoe Fluent Icons", 8.5F, System.Drawing.FontStyle.Regular);
            this.designer13.Location = new System.Drawing.Point(438, 0);
            this.designer13.Size = new System.Drawing.Size(24, 40);
            this.designer13.Text = "\uE70D";
            this.designer13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.designer13.Name = "designer13";
            this.designer10.Controls.Add(this.designer13);
            this.designer14 = new System.Windows.Forms.Label();
            this.designer14.AutoSize = false;
            this.designer14.BackColor = System.Drawing.Color.Transparent;
            this.designer14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.designer14.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.75F, System.Drawing.FontStyle.Regular);
            this.designer14.Location = new System.Drawing.Point(24, 216);
            this.designer14.Size = new System.Drawing.Size(230, 20);
            this.designer14.Text = "Target rate (BDT)";
            this.designer14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer14.Name = "designer14";
            this.Controls.Add(this.designer14);
            this.designer15 = new System.Windows.Forms.Panel();
            this.designer15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.designer15.Location = new System.Drawing.Point(24, 242);
            this.designer15.Size = new System.Drawing.Size(230, 40);
            this.designer15.Name = "designer15";
            this.Controls.Add(this.designer15);
            this.designer16 = new System.Windows.Forms.Label();
            this.designer16.AutoSize = false;
            this.designer16.BackColor = System.Drawing.Color.Transparent;
            this.designer16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.designer16.Font = new System.Drawing.Font("Cascadia Mono", 10F, System.Drawing.FontStyle.Regular);
            this.designer16.Location = new System.Drawing.Point(12, 0);
            this.designer16.Size = new System.Drawing.Size(206, 40);
            this.designer16.Text = "160.30";
            this.designer16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer16.Name = "designer16";
            this.designer15.Controls.Add(this.designer16);
            this.designer17 = new System.Windows.Forms.Label();
            this.designer17.AutoSize = false;
            this.designer17.BackColor = System.Drawing.Color.Transparent;
            this.designer17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.designer17.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.75F, System.Drawing.FontStyle.Regular);
            this.designer17.Location = new System.Drawing.Point(266, 216);
            this.designer17.Size = new System.Drawing.Size(230, 20);
            this.designer17.Text = "Quantity";
            this.designer17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer17.Name = "designer17";
            this.Controls.Add(this.designer17);
            this.designer18 = new System.Windows.Forms.Panel();
            this.designer18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.designer18.Location = new System.Drawing.Point(266, 242);
            this.designer18.Size = new System.Drawing.Size(230, 40);
            this.designer18.Name = "designer18";
            this.Controls.Add(this.designer18);
            this.designer19 = new System.Windows.Forms.Label();
            this.designer19.AutoSize = false;
            this.designer19.BackColor = System.Drawing.Color.Transparent;
            this.designer19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(133)))), ((int)(((byte)(116)))), ((int)(((byte)(173)))));
            this.designer19.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular);
            this.designer19.Location = new System.Drawing.Point(12, 0);
            this.designer19.Size = new System.Drawing.Size(206, 40);
            this.designer19.Text = "e.g. 500";
            this.designer19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer19.Name = "designer19";
            this.designer18.Controls.Add(this.designer19);
            this.designer20 = new System.Windows.Forms.Label();
            this.designer20.AutoSize = false;
            this.designer20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.designer20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(123)))));
            this.designer20.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular);
            this.designer20.Location = new System.Drawing.Point(24, 298);
            this.designer20.Size = new System.Drawing.Size(472, 64);
            this.designer20.Text = "EdgeTrade checks the live open.er-api.com rate every 30 seconds. When 1 GBP falls to or below your target, you get an alert to buy.";
            this.designer20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.designer20.Name = "designer20";
            this.Controls.Add(this.designer20);
            this.designer21 = new System.Windows.Forms.Panel();
            this.designer21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(12)))), ((int)(((byte)(39)))));
            this.designer21.Location = new System.Drawing.Point(0, 382);
            this.designer21.Size = new System.Drawing.Size(520, 68);
            this.designer21.Name = "designer21";
            this.Controls.Add(this.designer21);
            this.btnActivateWatcher = new System.Windows.Forms.Button();
            this.btnActivateWatcher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.btnActivateWatcher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivateWatcher.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnActivateWatcher.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnActivateWatcher.Location = new System.Drawing.Point(344, 14);
            this.btnActivateWatcher.Size = new System.Drawing.Size(160, 40);
            this.btnActivateWatcher.Text = "Activate watcher";
            this.btnActivateWatcher.UseVisualStyleBackColor = false;
            this.btnActivateWatcher.Name = "btnActivateWatcher";
            this.btnActivateWatcher.Click += new System.EventHandler(this.btnActivateWatcher_Click);
            this.designer21.Controls.Add(this.btnActivateWatcher);
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.5F, System.Drawing.FontStyle.Regular);
            this.btnCancel.Location = new System.Drawing.Point(214, 14);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            this.designer21.Controls.Add(this.btnCancel);
            //
            // TargetOrderModal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(520, 450);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.Name = "TargetOrderModal";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel designer1;
        private System.Windows.Forms.Label designer2;
        private System.Windows.Forms.Label designer3;
        private System.Windows.Forms.Label btnClose;
        private System.Windows.Forms.Panel designer5;
        private System.Windows.Forms.Label designer6;
        private System.Windows.Forms.Label designer7;
        private System.Windows.Forms.Label designer8;
        private System.Windows.Forms.Label designer9;
        private System.Windows.Forms.Panel designer10;
        private System.Windows.Forms.Label designer11;
        private System.Windows.Forms.Label designer12;
        private System.Windows.Forms.Label designer13;
        private System.Windows.Forms.Label designer14;
        private System.Windows.Forms.Panel designer15;
        private System.Windows.Forms.Label designer16;
        private System.Windows.Forms.Label designer17;
        private System.Windows.Forms.Panel designer18;
        private System.Windows.Forms.Label designer19;
        private System.Windows.Forms.Label designer20;
        private System.Windows.Forms.Panel designer21;
        private System.Windows.Forms.Button btnActivateWatcher;
        private System.Windows.Forms.Button btnCancel;
    }
}
