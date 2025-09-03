namespace BibliotecaOrion
{
    partial class MenuPrincipalForm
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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDevolucionLibros = new System.Windows.Forms.Button();
            this.btnPrestamoLibros = new System.Windows.Forms.Button();
            this.btnBusquedaLibros = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Franklin Gothic Heavy", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(251, 21);
            this.lblTitulo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(206, 28);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "BIBLIOTECA ORION";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.groupBox1.Controls.Add(this.btnDevolucionLibros);
            this.groupBox1.Controls.Add(this.btnPrestamoLibros);
            this.groupBox1.Controls.Add(this.btnBusquedaLibros);
            this.groupBox1.Location = new System.Drawing.Point(136, 69);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(421, 312);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // btnDevolucionLibros
            // 
            this.btnDevolucionLibros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.btnDevolucionLibros.Font = new System.Drawing.Font("Franklin Gothic Heavy", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDevolucionLibros.Image = global::BibliotecaOrion.Properties.Resources._3;
            this.btnDevolucionLibros.Location = new System.Drawing.Point(126, 219);
            this.btnDevolucionLibros.Margin = new System.Windows.Forms.Padding(2);
            this.btnDevolucionLibros.Name = "btnDevolucionLibros";
            this.btnDevolucionLibros.Size = new System.Drawing.Size(177, 74);
            this.btnDevolucionLibros.TabIndex = 2;
            this.btnDevolucionLibros.Text = "Devolución de Libros";
            this.btnDevolucionLibros.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDevolucionLibros.UseVisualStyleBackColor = false;
            this.btnDevolucionLibros.Click += new System.EventHandler(this.btnDevolucionLibros_Click);
            // 
            // btnPrestamoLibros
            // 
            this.btnPrestamoLibros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.btnPrestamoLibros.Font = new System.Drawing.Font("Franklin Gothic Heavy", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrestamoLibros.Image = global::BibliotecaOrion.Properties.Resources._1;
            this.btnPrestamoLibros.Location = new System.Drawing.Point(126, 127);
            this.btnPrestamoLibros.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrestamoLibros.Name = "btnPrestamoLibros";
            this.btnPrestamoLibros.Size = new System.Drawing.Size(177, 74);
            this.btnPrestamoLibros.TabIndex = 1;
            this.btnPrestamoLibros.Text = "Prestamo de Libros";
            this.btnPrestamoLibros.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPrestamoLibros.UseVisualStyleBackColor = false;
            this.btnPrestamoLibros.Click += new System.EventHandler(this.btnPrestamoLibros_Click);
            // 
            // btnBusquedaLibros
            // 
            this.btnBusquedaLibros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this.btnBusquedaLibros.Font = new System.Drawing.Font("Franklin Gothic Heavy", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBusquedaLibros.Image = global::BibliotecaOrion.Properties.Resources._2;
            this.btnBusquedaLibros.Location = new System.Drawing.Point(126, 31);
            this.btnBusquedaLibros.Margin = new System.Windows.Forms.Padding(2);
            this.btnBusquedaLibros.Name = "btnBusquedaLibros";
            this.btnBusquedaLibros.Size = new System.Drawing.Size(177, 74);
            this.btnBusquedaLibros.TabIndex = 0;
            this.btnBusquedaLibros.Text = "Busqueda de Libros";
            this.btnBusquedaLibros.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBusquedaLibros.UseVisualStyleBackColor = false;
            this.btnBusquedaLibros.Click += new System.EventHandler(this.btnBusquedaLibros_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(136)))), ((int)(((byte)(128)))));
            this.btnSalir.Font = new System.Drawing.Font("Franklin Gothic Heavy", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.Location = new System.Drawing.Point(554, 409);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(2);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(92, 35);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // MenuPrincipalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(181)))), ((int)(((byte)(184)))));
            this.ClientSize = new System.Drawing.Size(670, 466);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblTitulo);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "MenuPrincipalForm";
            this.Text = "MenuPrincipal";
            this.Load += new System.EventHandler(this.MenuPrincipalForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnBusquedaLibros;
        private System.Windows.Forms.Button btnDevolucionLibros;
        private System.Windows.Forms.Button btnPrestamoLibros;
        private System.Windows.Forms.Button btnSalir;
    }
}