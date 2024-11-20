namespace CapaPresentacion
{
    partial class Consulta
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
            this.lblHorario = new System.Windows.Forms.Label();
            this.lblHorarioCorte = new System.Windows.Forms.Label();
            this.lblSubestacion = new System.Windows.Forms.Label();
            this.cmbSubestacion = new System.Windows.Forms.ComboBox();
            this.txtSubestacion = new System.Windows.Forms.TextBox();
            this.lstSubestaciones = new System.Windows.Forms.ListBox();
            this.chkPregunta = new System.Windows.Forms.CheckBox();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.chkPregunta);
            this.panel2.Controls.Add(this.lstSubestaciones);
            this.panel2.Controls.Add(this.txtSubestacion);
            this.panel2.Controls.Add(this.lblHorario);
            this.panel2.Controls.Add(this.lblHorarioCorte);
            this.panel2.Controls.Add(this.lblSubestacion);
            this.panel2.Controls.Add(this.cmbSubestacion);
            this.panel2.Location = new System.Drawing.Point(0, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(468, 273);
            this.panel2.TabIndex = 5;
            // 
            // lblHorario
            // 
            this.lblHorario.AutoSize = true;
            this.lblHorario.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.lblHorario.Location = new System.Drawing.Point(93, 210);
            this.lblHorario.Name = "lblHorario";
            this.lblHorario.Size = new System.Drawing.Size(110, 31);
            this.lblHorario.TabIndex = 3;
            this.lblHorario.Text = "Horario";
            // 
            // lblHorarioCorte
            // 
            this.lblHorarioCorte.AutoSize = true;
            this.lblHorarioCorte.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorarioCorte.Location = new System.Drawing.Point(35, 150);
            this.lblHorarioCorte.Name = "lblHorarioCorte";
            this.lblHorarioCorte.Size = new System.Drawing.Size(168, 24);
            this.lblHorarioCorte.TabIndex = 2;
            this.lblHorarioCorte.Text = "Horario de corte:";
            // 
            // lblSubestacion
            // 
            this.lblSubestacion.AutoSize = true;
            this.lblSubestacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubestacion.Location = new System.Drawing.Point(23, 23);
            this.lblSubestacion.Name = "lblSubestacion";
            this.lblSubestacion.Size = new System.Drawing.Size(131, 24);
            this.lblSubestacion.TabIndex = 1;
            this.lblSubestacion.Text = "Subestacion:";
            // 
            // cmbSubestacion
            // 
            this.cmbSubestacion.BackColor = System.Drawing.Color.Thistle;
            this.cmbSubestacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubestacion.FormattingEnabled = true;
            this.cmbSubestacion.Location = new System.Drawing.Point(27, 50);
            this.cmbSubestacion.Name = "cmbSubestacion";
            this.cmbSubestacion.Size = new System.Drawing.Size(308, 24);
            this.cmbSubestacion.TabIndex = 0;
            this.cmbSubestacion.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.cmbSubestacion.TextChanged += new System.EventHandler(this.cmbSubestacion_TextChanged);
            // 
            // txtSubestacion
            // 
            this.txtSubestacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubestacion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.txtSubestacion.Location = new System.Drawing.Point(27, 80);
            this.txtSubestacion.Name = "txtSubestacion";
            this.txtSubestacion.Size = new System.Drawing.Size(176, 22);
            this.txtSubestacion.TabIndex = 4;
            this.txtSubestacion.TextChanged += new System.EventHandler(this.txtSubestacion_TextChanged);
            // 
            // lstSubestaciones
            // 
            this.lstSubestaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstSubestaciones.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.lstSubestaciones.FormattingEnabled = true;
            this.lstSubestaciones.ItemHeight = 15;
            this.lstSubestaciones.Location = new System.Drawing.Point(237, 50);
            this.lstSubestaciones.Name = "lstSubestaciones";
            this.lstSubestaciones.Size = new System.Drawing.Size(201, 94);
            this.lstSubestaciones.TabIndex = 5;
            this.lstSubestaciones.SelectedIndexChanged += new System.EventHandler(this.lstSubestaciones_SelectedIndexChanged);
            // 
            // chkPregunta
            // 
            this.chkPregunta.AutoSize = true;
            this.chkPregunta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPregunta.Location = new System.Drawing.Point(263, 11);
            this.chkPregunta.Name = "chkPregunta";
            this.chkPregunta.Size = new System.Drawing.Size(193, 20);
            this.chkPregunta.TabIndex = 6;
            this.chkPregunta.Text = "Desea buscar por Nombre?";
            this.chkPregunta.UseVisualStyleBackColor = true;
            this.chkPregunta.CheckedChanged += new System.EventHandler(this.chkPregunta_CheckedChanged);
            // 
            // Consulta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 273);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Consulta";
            this.Text = "Consulta";
            this.Load += new System.EventHandler(this.Consulta_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblHorario;
        private System.Windows.Forms.Label lblHorarioCorte;
        private System.Windows.Forms.Label lblSubestacion;
        private System.Windows.Forms.ComboBox cmbSubestacion;
        private System.Windows.Forms.ListBox lstSubestaciones;
        private System.Windows.Forms.TextBox txtSubestacion;
        private System.Windows.Forms.CheckBox chkPregunta;
    }
}