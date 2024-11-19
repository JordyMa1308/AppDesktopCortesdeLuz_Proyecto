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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblSubestacion = new System.Windows.Forms.Label();
            this.cmbSubestacion = new System.Windows.Forms.ComboBox();
            this.panel5 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.panelRespuesta.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.panelRespuesta);
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Controls.Add(this.lblSubestacion);
            this.panel2.Controls.Add(this.cmbSubestacion);
            this.panel2.Location = new System.Drawing.Point(52, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(498, 260);
            this.panel2.TabIndex = 9;
            // 
            // panelRespuesta
            // 
            this.panelRespuesta.Controls.Add(this.label1);
            this.panelRespuesta.Controls.Add(this.lblHorario);
            this.panelRespuesta.Location = new System.Drawing.Point(114, 103);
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel1.Location = new System.Drawing.Point(470, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(55, 260);
            this.panel1.TabIndex = 7;
            // 
            // lblSubestacion
            // 
            this.lblSubestacion.AutoSize = true;
            this.lblSubestacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubestacion.Location = new System.Drawing.Point(35, 10);
            this.lblSubestacion.Name = "lblSubestacion";
            this.lblSubestacion.Size = new System.Drawing.Size(131, 24);
            this.lblSubestacion.TabIndex = 1;
            this.lblSubestacion.Text = "Subestacion:";
            // 
            // cmbSubestacion
            // 
            this.cmbSubestacion.FormattingEnabled = true;
            this.cmbSubestacion.Location = new System.Drawing.Point(39, 37);
            this.cmbSubestacion.Name = "cmbSubestacion";
            this.cmbSubestacion.Size = new System.Drawing.Size(308, 21);
            this.cmbSubestacion.TabIndex = 0;
            this.cmbSubestacion.SelectedIndexChanged += new System.EventHandler(this.cmbSubestacion_SelectedIndexChanged);
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel5.Controls.Add(this.pictureBox3);
            this.panel5.Controls.Add(this.pictureBox4);
            this.panel5.Controls.Add(this.label2);
            this.panel5.Location = new System.Drawing.Point(-2, 257);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(604, 62);
            this.panel5.TabIndex = 8;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::CapaPresentacion.Properties.Resources.question_mark_icon_151137;
            this.pictureBox3.Location = new System.Drawing.Point(425, 11);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(51, 43);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::CapaPresentacion.Properties.Resources.question_mark_icon_151137;
            this.pictureBox4.Location = new System.Drawing.Point(107, 9);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(51, 43);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 2;
            this.pictureBox4.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(232, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 33);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pregunta";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel3.Location = new System.Drawing.Point(-2, -1);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(55, 260);
            this.panel3.TabIndex = 6;
            // 
            // Pregunta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 318);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Pregunta";
            this.Text = "Pregunta";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Pregunta_FormClosing);
            this.Load += new System.EventHandler(this.Pregunta_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelRespuesta.ResumeLayout(false);
            this.panelRespuesta.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblHorario;
        private System.Windows.Forms.Label lblSubestacion;
        private System.Windows.Forms.ComboBox cmbSubestacion;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panelRespuesta;
        private System.Windows.Forms.Label label1;
    }
}