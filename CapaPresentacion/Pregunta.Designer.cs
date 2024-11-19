namespace CapaPresentacion
{
    partial class Pregunta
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
            this.panelRespuesta = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblHorario = new System.Windows.Forms.Label();
            this.lblSubestacion = new System.Windows.Forms.Label();
            this.cmbSubestacion = new System.Windows.Forms.ComboBox();
            this.panel2.SuspendLayout();
            this.panelRespuesta.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.panelRespuesta);
            this.panel2.Controls.Add(this.lblSubestacion);
            this.panel2.Controls.Add(this.cmbSubestacion);
            this.panel2.Location = new System.Drawing.Point(-1, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(468, 273);
            this.panel2.TabIndex = 9;
            // 
            // panelRespuesta
            // 
            this.panelRespuesta.Controls.Add(this.label1);
            this.panelRespuesta.Controls.Add(this.lblHorario);
            this.panelRespuesta.Location = new System.Drawing.Point(84, 99);
            this.panelRespuesta.Name = "panelRespuesta";
            this.panelRespuesta.Size = new System.Drawing.Size(263, 139);
            this.panelRespuesta.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 24);
            this.label1.TabIndex = 5;
            this.label1.Text = "Tiene luz?";
            // 
            // lblHorario
            // 
            this.lblHorario.AutoSize = true;
            this.lblHorario.BackColor = System.Drawing.Color.Transparent;
            this.lblHorario.Font = new System.Drawing.Font("Microsoft Sans Serif", 72F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHorario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.lblHorario.Location = new System.Drawing.Point(73, 31);
            this.lblHorario.Name = "lblHorario";
            this.lblHorario.Size = new System.Drawing.Size(116, 108);
            this.lblHorario.TabIndex = 3;
            this.lblHorario.Text = "si";
            // 
            // lblSubestacion
            // 
            this.lblSubestacion.AutoSize = true;
            this.lblSubestacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubestacion.Location = new System.Drawing.Point(64, 19);
            this.lblSubestacion.Name = "lblSubestacion";
            this.lblSubestacion.Size = new System.Drawing.Size(131, 24);
            this.lblSubestacion.TabIndex = 1;
            this.lblSubestacion.Text = "Subestacion:";
            // 
            // cmbSubestacion
            // 
            this.cmbSubestacion.BackColor = System.Drawing.Color.Thistle;
            this.cmbSubestacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSubestacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSubestacion.ForeColor = System.Drawing.Color.Black;
            this.cmbSubestacion.FormattingEnabled = true;
            this.cmbSubestacion.Location = new System.Drawing.Point(68, 46);
            this.cmbSubestacion.Name = "cmbSubestacion";
            this.cmbSubestacion.Size = new System.Drawing.Size(308, 24);
            this.cmbSubestacion.TabIndex = 0;
            this.cmbSubestacion.SelectedIndexChanged += new System.EventHandler(this.cmbSubestacion_SelectedIndexChanged);
            // 
            // Pregunta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 273);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Pregunta";
            this.Text = "Pregunta";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Pregunta_FormClosing);
            this.Load += new System.EventHandler(this.Pregunta_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelRespuesta.ResumeLayout(false);
            this.panelRespuesta.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblHorario;
        private System.Windows.Forms.Label lblSubestacion;
        private System.Windows.Forms.ComboBox cmbSubestacion;
        private System.Windows.Forms.Panel panelRespuesta;
        private System.Windows.Forms.Label label1;
    }
}