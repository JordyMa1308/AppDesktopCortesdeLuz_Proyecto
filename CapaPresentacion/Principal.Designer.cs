namespace CapaPresentacion
{
    partial class Principal
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Principal));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnTengoLuz = new System.Windows.Forms.Button();
            this.btnConsulta = new System.Windows.Forms.Button();
            this.btnBusquedad = new System.Windows.Forms.Button();
            this.panelContenedor = new System.Windows.Forms.Panel();
            this.pbLogoEEQ = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.panelContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoEEQ)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-1, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(600, 30);
            this.panel1.TabIndex = 0;
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(556, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(22, 22);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(31, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cliente";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel2.Controls.Add(this.btnTengoLuz);
            this.panel2.Controls.Add(this.btnConsulta);
            this.panel2.Controls.Add(this.btnBusquedad);
            this.panel2.Location = new System.Drawing.Point(-1, 30);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(600, 52);
            this.panel2.TabIndex = 1;
            // 
            // btnTengoLuz
            // 
            this.btnTengoLuz.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnTengoLuz.FlatAppearance.BorderSize = 2;
            this.btnTengoLuz.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.btnTengoLuz.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.btnTengoLuz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTengoLuz.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTengoLuz.Image = ((System.Drawing.Image)(resources.GetObject("btnTengoLuz.Image")));
            this.btnTengoLuz.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTengoLuz.Location = new System.Drawing.Point(451, 6);
            this.btnTengoLuz.Name = "btnTengoLuz";
            this.btnTengoLuz.Size = new System.Drawing.Size(127, 43);
            this.btnTengoLuz.TabIndex = 4;
            this.btnTengoLuz.Text = "Tengo Luz?";
            this.btnTengoLuz.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnTengoLuz.UseVisualStyleBackColor = true;
            this.btnTengoLuz.Click += new System.EventHandler(this.btnTengoLuz_Click);
            // 
            // btnConsulta
            // 
            this.btnConsulta.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnConsulta.FlatAppearance.BorderSize = 2;
            this.btnConsulta.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.btnConsulta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.btnConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsulta.Image = global::CapaPresentacion.Properties.Resources.button_icon_213463;
            this.btnConsulta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConsulta.Location = new System.Drawing.Point(235, 6);
            this.btnConsulta.Name = "btnConsulta";
            this.btnConsulta.Size = new System.Drawing.Size(118, 43);
            this.btnConsulta.TabIndex = 3;
            this.btnConsulta.Text = "Consulta";
            this.btnConsulta.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnConsulta.UseVisualStyleBackColor = true;
            this.btnConsulta.Click += new System.EventHandler(this.btnConsulta_Click);
            // 
            // btnBusquedad
            // 
            this.btnBusquedad.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnBusquedad.FlatAppearance.BorderSize = 2;
            this.btnBusquedad.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.btnBusquedad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(38)))), ((int)(((byte)(107)))));
            this.btnBusquedad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBusquedad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBusquedad.Image = global::CapaPresentacion.Properties.Resources.search_icon_125165__1_;
            this.btnBusquedad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBusquedad.Location = new System.Drawing.Point(24, 6);
            this.btnBusquedad.Name = "btnBusquedad";
            this.btnBusquedad.Size = new System.Drawing.Size(118, 43);
            this.btnBusquedad.TabIndex = 2;
            this.btnBusquedad.Text = "Busqueda";
            this.btnBusquedad.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBusquedad.UseVisualStyleBackColor = true;
            this.btnBusquedad.Click += new System.EventHandler(this.btnBusquedad_Click);
            // 
            // panelContenedor
            // 
            this.panelContenedor.BackColor = System.Drawing.Color.White;
            this.panelContenedor.Controls.Add(this.pbLogoEEQ);
            this.panelContenedor.Location = new System.Drawing.Point(64, 82);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(468, 273);
            this.panelContenedor.TabIndex = 2;
            // 
            // pbLogoEEQ
            // 
            this.pbLogoEEQ.Image = global::CapaPresentacion.Properties.Resources.fondo_EEQ;
            this.pbLogoEEQ.Location = new System.Drawing.Point(48, 30);
            this.pbLogoEEQ.Name = "pbLogoEEQ";
            this.pbLogoEEQ.Size = new System.Drawing.Size(363, 206);
            this.pbLogoEEQ.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogoEEQ.TabIndex = 0;
            this.pbLogoEEQ.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel3.Location = new System.Drawing.Point(-1, 353);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(600, 47);
            this.panel3.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel4.Location = new System.Drawing.Point(-1, 82);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(66, 273);
            this.panel4.TabIndex = 4;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(199)))), ((int)(((byte)(9)))));
            this.panel5.Location = new System.Drawing.Point(529, 82);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(70, 273);
            this.panel5.TabIndex = 5;
            // 
            // Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Principal";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Principal_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Principal_MouseDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panelContenedor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoEEQ)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnBusquedad;
        private System.Windows.Forms.Button btnTengoLuz;
        private System.Windows.Forms.Button btnConsulta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.PictureBox pbLogoEEQ;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
    }
}

