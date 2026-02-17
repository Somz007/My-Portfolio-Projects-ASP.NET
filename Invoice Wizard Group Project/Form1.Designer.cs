
namespace Invoice_Wizard_Group_Project
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.sideMenu = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ClientButton = new System.Windows.Forms.Button();
            this.CompanyButton = new System.Windows.Forms.Button();
            this.InvoiceButton = new System.Windows.Forms.Button();
            this.sideMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // sideMenu
            // 
            this.sideMenu.BackColor = System.Drawing.Color.Aqua;
            this.sideMenu.Controls.Add(this.InvoiceButton);
            this.sideMenu.Controls.Add(this.CompanyButton);
            this.sideMenu.Controls.Add(this.ClientButton);
            this.sideMenu.Controls.Add(this.pictureBox1);
            this.sideMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.sideMenu.Location = new System.Drawing.Point(0, 0);
            this.sideMenu.Name = "sideMenu";
            this.sideMenu.Size = new System.Drawing.Size(314, 805);
            this.sideMenu.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightCyan;
            this.pictureBox1.Location = new System.Drawing.Point(94, 38);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(125, 62);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // ClientButton
            // 
            this.ClientButton.BackColor = System.Drawing.Color.Cyan;
            this.ClientButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.ClientButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ClientButton.Location = new System.Drawing.Point(0, 106);
            this.ClientButton.Name = "ClientButton";
            this.ClientButton.Size = new System.Drawing.Size(314, 73);
            this.ClientButton.TabIndex = 1;
            this.ClientButton.Text = "Client";
            this.ClientButton.UseVisualStyleBackColor = false;
            // 
            // CompanyButton
            // 
            this.CompanyButton.BackColor = System.Drawing.Color.Cyan;
            this.CompanyButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.CompanyButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.CompanyButton.Location = new System.Drawing.Point(-3, 264);
            this.CompanyButton.Name = "CompanyButton";
            this.CompanyButton.Size = new System.Drawing.Size(314, 73);
            this.CompanyButton.TabIndex = 2;
            this.CompanyButton.Text = "Company";
            this.CompanyButton.UseVisualStyleBackColor = false;
            // 
            // InvoiceButton
            // 
            this.InvoiceButton.BackColor = System.Drawing.Color.Cyan;
            this.InvoiceButton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.InvoiceButton.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.InvoiceButton.Location = new System.Drawing.Point(-3, 185);
            this.InvoiceButton.Name = "InvoiceButton";
            this.InvoiceButton.Size = new System.Drawing.Size(314, 73);
            this.InvoiceButton.TabIndex = 3;
            this.InvoiceButton.Text = "Invoice";
            this.InvoiceButton.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1346, 805);
            this.Controls.Add(this.sideMenu);
            this.Name = "Form1";
            this.Text = "Invoice Wizard";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.sideMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sideMenu;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button InvoiceButton;
        private System.Windows.Forms.Button CompanyButton;
        private System.Windows.Forms.Button ClientButton;
    }
}

