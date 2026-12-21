namespace EdgeTrade.Forms
{
    partial class TakeAdForm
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
            this.pnlAd = new System.Windows.Forms.Panel();
            this.lblAdPriceCaption = new System.Windows.Forms.Label();
            this.lblAdPrice = new System.Windows.Forms.Label();
            this.lblAdAvailableCaption = new System.Windows.Forms.Label();
            this.lblAdAvailable = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.btnMax = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlHold = new System.Windows.Forms.Panel();
            this.lblHold = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlAd.SuspendLayout();
            this.pnlHold.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Variable Display Semib", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(32, 24);
            this.lblTitle.Text = "Buy USD from seller";
            this.lblTitle.Name = "lblTitle";
            // 
            // pnlAd
            // 
            this.pnlAd.Controls.Add(this.lblAdPriceCaption);
            this.pnlAd.Controls.Add(this.lblAdPrice);
            this.pnlAd.Controls.Add(this.lblAdAvailableCaption);
            this.pnlAd.Controls.Add(this.lblAdAvailable);
            this.pnlAd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(22)))), ((int)(((byte)(63)))));
            this.pnlAd.Location = new System.Drawing.Point(34, 70);
            this.pnlAd.Size = new System.Drawing.Size(412, 84);
            this.pnlAd.Name = "pnlAd";
            // 
            // lblAdPriceCaption
            // 
            this.lblAdPriceCaption.AutoSize = true;
            this.lblAdPriceCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdPriceCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblAdPriceCaption.Location = new System.Drawing.Point(16, 12);
            this.lblAdPriceCaption.Text = "PRICE";
            this.lblAdPriceCaption.Name = "lblAdPriceCaption";
            // 
            // lblAdPrice
            // 
            this.lblAdPrice.AutoSize = true;
            this.lblAdPrice.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.lblAdPrice.Location = new System.Drawing.Point(16, 34);
            this.lblAdPrice.Text = "0";
            this.lblAdPrice.Name = "lblAdPrice";
            // 
            // lblAdAvailableCaption
            // 
            this.lblAdAvailableCaption.AutoSize = true;
            this.lblAdAvailableCaption.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdAvailableCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(163)))), ((int)(((byte)(214)))));
            this.lblAdAvailableCaption.Location = new System.Drawing.Point(220, 12);
            this.lblAdAvailableCaption.Text = "AVAILABLE";
            this.lblAdAvailableCaption.Name = "lblAdAvailableCaption";
            // 
            // lblAdAvailable
            // 
            this.lblAdAvailable.AutoSize = true;
            this.lblAdAvailable.Font = new System.Drawing.Font("Bahnschrift SemiBold", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdAvailable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblAdAvailable.Location = new System.Drawing.Point(220, 34);
            this.lblAdAvailable.Text = "0";
            this.lblAdAvailable.Name = "lblAdAvailable";
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblQuantity.Location = new System.Drawing.Point(34, 172);
            this.lblQuantity.Text = "How much USD?";
            this.lblQuantity.Name = "lblQuantity";
            // 
            // txtQuantity
            // 
            this.txtQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(18)))), ((int)(((byte)(54)))));
            this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI Variable Text", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.txtQuantity.Location = new System.Drawing.Point(34, 194);
            this.txtQuantity.Size = new System.Drawing.Size(300, 27);
            this.txtQuantity.TabIndex = 0;
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.TextChanged += new System.EventHandler(this.txtQuantity_TextChanged);
            // 
            // btnMax
            // 
            this.btnMax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnMax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMax.FlatAppearance.BorderSize = 0;
            this.btnMax.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnMax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMax.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnMax.Location = new System.Drawing.Point(346, 194);
            this.btnMax.Size = new System.Drawing.Size(100, 29);
            this.btnMax.TabIndex = 1;
            this.btnMax.Text = "Max";
            this.btnMax.UseVisualStyleBackColor = false;
            this.btnMax.Name = "btnMax";
            this.btnMax.Click += new System.EventHandler(this.btnMax_Click);
            // 
            // lblSummary
            // 
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.lblSummary.Location = new System.Drawing.Point(34, 240);
            this.lblSummary.Size = new System.Drawing.Size(412, 48);
            this.lblSummary.Text = "";
            this.lblSummary.Name = "lblSummary";
            // 
            // pnlHold
            // 
            this.pnlHold.Controls.Add(this.lblHold);
            this.pnlHold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.pnlHold.Location = new System.Drawing.Point(34, 296);
            this.pnlHold.Size = new System.Drawing.Size(412, 88);
            this.pnlHold.Name = "pnlHold";
            // 
            // lblHold
            // 
            this.lblHold.Font = new System.Drawing.Font("Segoe UI Variable Text", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(213)))), ((int)(((byte)(79)))));
            this.lblHold.Location = new System.Drawing.Point(14, 12);
            this.lblHold.Size = new System.Drawing.Size(384, 64);
            this.lblHold.Text = "Your money is held by EdgeTrade. Nothing is paid until the seller confirms the payment arrived and an admin approves the trade. If it is rejected, everyone is refunded.";
            this.lblHold.Name = "lblHold";
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(147)))));
            this.lblError.Location = new System.Drawing.Point(34, 392);
            this.lblError.Size = new System.Drawing.Size(412, 52);
            this.lblError.Text = "";
            this.lblError.Name = "lblError";
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(224)))), ((int)(((byte)(161)))));
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI Variable Text Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(11)))), ((int)(((byte)(46)))));
            this.btnConfirm.Location = new System.Drawing.Point(34, 460);
            this.btnConfirm.Size = new System.Drawing.Size(200, 44);
            this.btnConfirm.TabIndex = 2;
            this.btnConfirm.Text = "Confirm";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(32)))), ((int)(((byte)(90)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(44)))), ((int)(((byte)(104)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.btnCancel.Location = new System.Drawing.Point(246, 460);
            this.btnCancel.Size = new System.Drawing.Size(200, 44);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // TakeAdForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(16)))), ((int)(((byte)(48)))));
            this.AcceptButton = this.btnConfirm;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 540);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlAd);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.btnMax);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.pnlHold);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI Variable Text", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EdgeTrade - Trade";
            this.Name = "TakeAdForm";
            this.Load += new System.EventHandler(this.TakeAdForm_Load);
            this.pnlAd.ResumeLayout(false);
            this.pnlAd.PerformLayout();
            this.pnlHold.ResumeLayout(false);
            this.pnlHold.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlAd;
        private System.Windows.Forms.Label lblAdPriceCaption;
        private System.Windows.Forms.Label lblAdPrice;
        private System.Windows.Forms.Label lblAdAvailableCaption;
        private System.Windows.Forms.Label lblAdAvailable;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Button btnMax;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Panel pnlHold;
        private System.Windows.Forms.Label lblHold;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}
