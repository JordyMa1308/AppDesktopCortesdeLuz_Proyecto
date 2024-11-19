namespace CapaPresentacion
{
    partial class Busqueda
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.lstSubestaciones = new System.Windows.Forms.ListBox();
            this.txtSector = new System.Windows.Forms.TextBox();
            this.lblSector = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.btnConsultar);
            this.panel2.Controls.Add(this.lstSubestaciones);
            this.panel2.Controls.Add(this.txtSector);
            this.panel2.Controls.Add(this.lblSector);
            this.panel2.Location = new System.Drawing.Point(-1, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(602, 319);
            this.panel2.TabIndex = 9;
            // 
            // btnConsultar
            // 
            this.btnConsultar.Location = new System.Drawing.Point(290, 54);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(75, 23);
            this.btnConsultar.TabIndex = 8;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);
            // 
            // lstSubestaciones
            // 
            this.lstSubestaciones.FormattingEnabled = true;
            this.lstSubestaciones.Location = new System.Drawing.Point(168, 112);
            this.lstSubestaciones.Name = "lstSubestaciones";
            this.lstSubestaciones.Size = new System.Drawing.Size(245, 160);
            this.lstSubestaciones.TabIndex = 5;
            // 
            // txtSector
            // 
            this.txtSector.Location = new System.Drawing.Point(32, 54);
            this.txtSector.Name = "txtSector";
            this.txtSector.Size = new System.Drawing.Size(234, 20);
            this.txtSector.TabIndex = 4;
            this.txtSector.TextChanged += new System.EventHandler(this.txtSector_TextChanged);
            // 
            // lblSector
            // 
            this.lblSector.AutoSize = true;
            this.lblSector.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSector.Location = new System.Drawing.Point(28, 27);
            this.lblSector.Name = "lblSector";
            this.lblSector.Size = new System.Drawing.Size(76, 24);
            this.lblSector.TabIndex = 1;
            this.lblSector.Text = "Sector:";
            this.lblSector.Click += new System.EventHandler(this.lblSector_Click);
            // 
            // Busqueda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 318);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Busqueda";
            this.Text = "Busqueda";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Busqueda_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Busqueda_FormClosed);
            this.Load += new System.EventHandler(this.Busqueda_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblSector;
        private System.Windows.Forms.TextBox txtSector;
        private System.Windows.Forms.ListBox lstSubestaciones;
        private System.Windows.Forms.Button btnConsultar;
    }
}