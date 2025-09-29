namespace NominaPractica2.Formularios
{
    partial class Horas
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblRegular = new System.Windows.Forms.Label();
            this.lblDouble = new System.Windows.Forms.Label();
            this.lblOvertime = new System.Windows.Forms.Label();
            this.txtRegular = new System.Windows.Forms.TextBox();
            this.txtDouble = new System.Windows.Forms.TextBox();
            this.txtOvertime = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(124, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Valor de las Horas";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblRegular
            // 
            this.lblRegular.AutoSize = true;
            this.lblRegular.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegular.Location = new System.Drawing.Point(12, 127);
            this.lblRegular.Name = "lblRegular";
            this.lblRegular.Size = new System.Drawing.Size(121, 32);
            this.lblRegular.TabIndex = 1;
            this.lblRegular.Text = "Regular";
            // 
            // lblDouble
            // 
            this.lblDouble.AutoSize = true;
            this.lblDouble.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDouble.Location = new System.Drawing.Point(12, 296);
            this.lblDouble.Name = "lblDouble";
            this.lblDouble.Size = new System.Drawing.Size(111, 32);
            this.lblDouble.TabIndex = 2;
            this.lblDouble.Text = "Double";
            // 
            // lblOvertime
            // 
            this.lblOvertime.AutoSize = true;
            this.lblOvertime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOvertime.Location = new System.Drawing.Point(12, 215);
            this.lblOvertime.Name = "lblOvertime";
            this.lblOvertime.Size = new System.Drawing.Size(137, 32);
            this.lblOvertime.TabIndex = 3;
            this.lblOvertime.Text = "Overtime";
            // 
            // txtRegular
            // 
            this.txtRegular.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRegular.Location = new System.Drawing.Point(250, 120);
            this.txtRegular.Name = "txtRegular";
            this.txtRegular.Size = new System.Drawing.Size(178, 39);
            this.txtRegular.TabIndex = 4;
            this.txtRegular.TextChanged += new System.EventHandler(this.GuardarYActualizar);
            // 
            // txtDouble
            // 
            this.txtDouble.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDouble.Location = new System.Drawing.Point(250, 289);
            this.txtDouble.Name = "txtDouble";
            this.txtDouble.Size = new System.Drawing.Size(178, 39);
            this.txtDouble.TabIndex = 5;
            // 
            // txtOvertime
            // 
            this.txtOvertime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOvertime.Location = new System.Drawing.Point(250, 208);
            this.txtOvertime.Name = "txtOvertime";
            this.txtOvertime.Size = new System.Drawing.Size(178, 39);
            this.txtOvertime.TabIndex = 6;
            this.txtOvertime.TextChanged += new System.EventHandler(this.GuardarYActualizar);
            // 
            // Horas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(562, 527);
            this.Controls.Add(this.txtOvertime);
            this.Controls.Add(this.txtDouble);
            this.Controls.Add(this.txtRegular);
            this.Controls.Add(this.lblOvertime);
            this.Controls.Add(this.lblDouble);
            this.Controls.Add(this.lblRegular);
            this.Controls.Add(this.label1);
            this.Name = "Horas";
            this.Text = "Horas";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblRegular;
        private System.Windows.Forms.Label lblDouble;
        private System.Windows.Forms.Label lblOvertime;
        private System.Windows.Forms.TextBox txtRegular;
        private System.Windows.Forms.TextBox txtDouble;
        private System.Windows.Forms.TextBox txtOvertime;
    }
}