namespace PRG521_FA3_10242
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.milesDrivenLabel = new System.Windows.Forms.Label();
            this.milesDriven = new System.Windows.Forms.TextBox();
            this.gallonsUsedLabel = new System.Windows.Forms.Label();
            this.gallonsUsed = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.milesPerGallonLabel = new System.Windows.Forms.Label();
            this.milesPerGallon = new System.Windows.Forms.TextBox();
            this.milesDrivenError = new System.Windows.Forms.ErrorProvider(this.components);
            this.gallonsOfGasUsedError = new System.Windows.Forms.ErrorProvider(this.components);
            this.claculateButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.milesDrivenError)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gallonsOfGasUsedError)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri Light", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(37, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(199, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mileage Efficiency Calculator";
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Location = new System.Drawing.Point(12, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(295, 2);
            this.label2.TabIndex = 1;
            // 
            // milesDrivenLabel
            // 
            this.milesDrivenLabel.AutoSize = true;
            this.milesDrivenLabel.Font = new System.Drawing.Font("Calibri Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.milesDrivenLabel.Location = new System.Drawing.Point(48, 86);
            this.milesDrivenLabel.Name = "milesDrivenLabel";
            this.milesDrivenLabel.Size = new System.Drawing.Size(71, 14);
            this.milesDrivenLabel.TabIndex = 2;
            this.milesDrivenLabel.Text = "Miles Driven:";
            // 
            // milesDriven
            // 
            this.milesDriven.Location = new System.Drawing.Point(183, 86);
            this.milesDriven.Name = "milesDriven";
            this.milesDriven.Size = new System.Drawing.Size(100, 20);
            this.milesDriven.TabIndex = 3;
            this.milesDriven.Validating += new System.ComponentModel.CancelEventHandler(this.milesDriven_Validating);
            // 
            // gallonsUsedLabel
            // 
            this.gallonsUsedLabel.AutoSize = true;
            this.gallonsUsedLabel.Font = new System.Drawing.Font("Calibri Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gallonsUsedLabel.Location = new System.Drawing.Point(14, 136);
            this.gallonsUsedLabel.Name = "gallonsUsedLabel";
            this.gallonsUsedLabel.Size = new System.Drawing.Size(108, 14);
            this.gallonsUsedLabel.TabIndex = 4;
            this.gallonsUsedLabel.Text = "Gallons of Gas used:";
            // 
            // gallonsUsed
            // 
            this.gallonsUsed.Location = new System.Drawing.Point(183, 128);
            this.gallonsUsed.Name = "gallonsUsed";
            this.gallonsUsed.Size = new System.Drawing.Size(100, 20);
            this.gallonsUsed.TabIndex = 5;
            this.gallonsUsed.Validating += new System.ComponentModel.CancelEventHandler(this.gallonsUsed_Validating);
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Location = new System.Drawing.Point(10, 175);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(295, 2);
            this.label5.TabIndex = 6;
            // 
            // milesPerGallonLabel
            // 
            this.milesPerGallonLabel.AutoSize = true;
            this.milesPerGallonLabel.Font = new System.Drawing.Font("Calibri Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.milesPerGallonLabel.Location = new System.Drawing.Point(17, 205);
            this.milesPerGallonLabel.Name = "milesPerGallonLabel";
            this.milesPerGallonLabel.Size = new System.Drawing.Size(127, 14);
            this.milesPerGallonLabel.TabIndex = 7;
            this.milesPerGallonLabel.Text = "Efficiency (Miles/Gallon)";
            // 
            // milesPerGallon
            // 
            this.milesPerGallon.Location = new System.Drawing.Point(183, 197);
            this.milesPerGallon.Name = "milesPerGallon";
            this.milesPerGallon.ReadOnly = true;
            this.milesPerGallon.Size = new System.Drawing.Size(100, 20);
            this.milesPerGallon.TabIndex = 8;
            // 
            // milesDrivenError
            // 
            this.milesDrivenError.ContainerControl = this;
            this.milesDrivenError.RightToLeft = true;
            // 
            // gallonsOfGasUsedError
            // 
            this.gallonsOfGasUsedError.ContainerControl = this;
            this.gallonsOfGasUsedError.RightToLeft = true;
            // 
            // claculateButton
            // 
            this.claculateButton.Font = new System.Drawing.Font("Calibri Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.claculateButton.Location = new System.Drawing.Point(110, 249);
            this.claculateButton.Name = "claculateButton";
            this.claculateButton.Size = new System.Drawing.Size(75, 23);
            this.claculateButton.TabIndex = 9;
            this.claculateButton.Text = "Calculate";
            this.claculateButton.UseVisualStyleBackColor = true;
            this.claculateButton.Click += new System.EventHandler(this.claculateButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(314, 284);
            this.Controls.Add(this.claculateButton);
            this.Controls.Add(this.milesPerGallon);
            this.Controls.Add(this.milesPerGallonLabel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.gallonsUsed);
            this.Controls.Add(this.gallonsUsedLabel);
            this.Controls.Add(this.milesDriven);
            this.Controls.Add(this.milesDrivenLabel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Mileage Efficiency";
            ((System.ComponentModel.ISupportInitialize)(this.milesDrivenError)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gallonsOfGasUsedError)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox milesPerGallon;
        private System.Windows.Forms.Label milesPerGallonLabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox gallonsUsed;
        private System.Windows.Forms.Label gallonsUsedLabel;
        private System.Windows.Forms.TextBox milesDriven;
        private System.Windows.Forms.Label milesDrivenLabel;
        private System.Windows.Forms.ErrorProvider milesDrivenError;
        private System.Windows.Forms.ErrorProvider gallonsOfGasUsedError;
        private System.Windows.Forms.Button claculateButton;
    }
}