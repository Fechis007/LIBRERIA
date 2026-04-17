namespace LIBRERIA
{
    partial class FormMenuUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMenuUsuario));
            this.panelIzquierdo = new System.Windows.Forms.Panel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnDevolucion = new System.Windows.Forms.Button();
            this.btnVerMisRentas = new System.Windows.Forms.Button();
            this.btnRentarLibro = new System.Windows.Forms.Button();
            this.btnConsultarLibros = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.panelIzquierdo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // panelIzquierdo
            // 
            this.panelIzquierdo.BackColor = System.Drawing.Color.MediumPurple;
            this.panelIzquierdo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelIzquierdo.Controls.Add(this.btnSalir);
            this.panelIzquierdo.Controls.Add(this.btnDevolucion);
            this.panelIzquierdo.Controls.Add(this.btnVerMisRentas);
            this.panelIzquierdo.Controls.Add(this.btnRentarLibro);
            this.panelIzquierdo.Controls.Add(this.btnConsultarLibros);
            this.panelIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelIzquierdo.Location = new System.Drawing.Point(0, 0);
            this.panelIzquierdo.Name = "panelIzquierdo";
            this.panelIzquierdo.Size = new System.Drawing.Size(200, 476);
            this.panelIzquierdo.TabIndex = 2;
            // 
            // btnSalir
            // 
            this.btnSalir.AutoSize = true;
            this.btnSalir.BackColor = System.Drawing.Color.BlueViolet;
            this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(10, 406);
            this.btnSalir.Margin = new System.Windows.Forms.Padding(10);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(167, 40);
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnDevolucion
            // 
            this.btnDevolucion.AutoSize = true;
            this.btnDevolucion.BackColor = System.Drawing.Color.BlueViolet;
            this.btnDevolucion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDevolucion.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDevolucion.ForeColor = System.Drawing.Color.White;
            this.btnDevolucion.Location = new System.Drawing.Point(10, 280);
            this.btnDevolucion.Margin = new System.Windows.Forms.Padding(10);
            this.btnDevolucion.Name = "btnDevolucion";
            this.btnDevolucion.Size = new System.Drawing.Size(167, 40);
            this.btnDevolucion.TabIndex = 4;
            this.btnDevolucion.Text = "Devolver Libro";
            this.btnDevolucion.UseVisualStyleBackColor = false;
            this.btnDevolucion.Click += new System.EventHandler(this.btnDevolucion_Click);
            // 
            // btnVerMisRentas
            // 
            this.btnVerMisRentas.AutoSize = true;
            this.btnVerMisRentas.BackColor = System.Drawing.Color.BlueViolet;
            this.btnVerMisRentas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerMisRentas.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerMisRentas.ForeColor = System.Drawing.Color.White;
            this.btnVerMisRentas.Location = new System.Drawing.Point(10, 200);
            this.btnVerMisRentas.Margin = new System.Windows.Forms.Padding(10);
            this.btnVerMisRentas.Name = "btnVerMisRentas";
            this.btnVerMisRentas.Size = new System.Drawing.Size(167, 40);
            this.btnVerMisRentas.TabIndex = 3;
            this.btnVerMisRentas.Text = "Mis Rentas";
            this.btnVerMisRentas.UseVisualStyleBackColor = false;
            this.btnVerMisRentas.Click += new System.EventHandler(this.BtnVerMisRentas_Click);
            // 
            // btnRentarLibro
            // 
            this.btnRentarLibro.AutoSize = true;
            this.btnRentarLibro.BackColor = System.Drawing.Color.BlueViolet;
            this.btnRentarLibro.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRentarLibro.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRentarLibro.ForeColor = System.Drawing.Color.White;
            this.btnRentarLibro.Location = new System.Drawing.Point(10, 117);
            this.btnRentarLibro.Margin = new System.Windows.Forms.Padding(10);
            this.btnRentarLibro.Name = "btnRentarLibro";
            this.btnRentarLibro.Size = new System.Drawing.Size(167, 40);
            this.btnRentarLibro.TabIndex = 1;
            this.btnRentarLibro.Text = "Rentar Libro";
            this.btnRentarLibro.UseVisualStyleBackColor = false;
            this.btnRentarLibro.Click += new System.EventHandler(this.BtnRentarLibro_Click);
            // 
            // btnConsultarLibros
            // 
            this.btnConsultarLibros.AutoSize = true;
            this.btnConsultarLibros.BackColor = System.Drawing.Color.BlueViolet;
            this.btnConsultarLibros.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConsultarLibros.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultarLibros.ForeColor = System.Drawing.Color.White;
            this.btnConsultarLibros.Location = new System.Drawing.Point(10, 39);
            this.btnConsultarLibros.Margin = new System.Windows.Forms.Padding(10);
            this.btnConsultarLibros.Name = "btnConsultarLibros";
            this.btnConsultarLibros.Size = new System.Drawing.Size(167, 40);
            this.btnConsultarLibros.TabIndex = 0;
            this.btnConsultarLibros.Text = "Consultar Libro";
            this.btnConsultarLibros.UseVisualStyleBackColor = false;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(494, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(232, 37);
            this.lblTitulo.TabIndex = 3;
            this.lblTitulo.Text = "MENÚ USUARIO";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // dgvDatos
            // 
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new System.Drawing.Point(219, 64);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.Size = new System.Drawing.Size(767, 365);
            this.dgvDatos.TabIndex = 4;
            this.dgvDatos.Click += new System.EventHandler(this.BtnConsultarLibros_Click);
            // 
            // FormMenuUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.ClientSize = new System.Drawing.Size(1007, 476);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.panelIzquierdo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormMenuUsuario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú de Usuario";
            this.Load += new System.EventHandler(this.FormMenuUsuario_Load);
            this.panelIzquierdo.ResumeLayout(false);
            this.panelIzquierdo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelIzquierdo;
        private System.Windows.Forms.Button btnVerMisRentas;
        private System.Windows.Forms.Button btnRentarLibro;
        private System.Windows.Forms.Button btnConsultarLibros;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnDevolucion;
    }
}