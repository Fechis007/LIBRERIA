namespace LIBRERIA
{
    partial class FormRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegistro));
            this.labelTitulo = new System.Windows.Forms.Label();
            this.txtContraConfi = new System.Windows.Forms.TextBox();
            this.txtNuevoUsuario = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lblVolverLogin = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.txtNuevaContra = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // labelTitulo
            // 
            this.labelTitulo.AutoSize = true;
            this.labelTitulo.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitulo.Location = new System.Drawing.Point(87, 49);
            this.labelTitulo.Name = "labelTitulo";
            this.labelTitulo.Size = new System.Drawing.Size(236, 50);
            this.labelTitulo.TabIndex = 1;
            this.labelTitulo.Text = "REGISTRATE";
            this.labelTitulo.Click += new System.EventHandler(this.labelTitulo_Click);
            // 
            // txtContraConfi
            // 
            this.txtContraConfi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContraConfi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContraConfi.ForeColor = System.Drawing.Color.Black;
            this.txtContraConfi.Location = new System.Drawing.Point(74, 254);
            this.txtContraConfi.Multiline = true;
            this.txtContraConfi.Name = "txtContraConfi";
            this.txtContraConfi.Size = new System.Drawing.Size(260, 35);
            this.txtContraConfi.TabIndex = 4;
            // 
            // txtNuevoUsuario
            // 
            this.txtNuevoUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNuevoUsuario.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevoUsuario.ForeColor = System.Drawing.Color.Black;
            this.txtNuevoUsuario.Location = new System.Drawing.Point(74, 134);
            this.txtNuevoUsuario.Multiline = true;
            this.txtNuevoUsuario.Name = "txtNuevoUsuario";
            this.txtNuevoUsuario.Size = new System.Drawing.Size(260, 35);
            this.txtNuevoUsuario.TabIndex = 3;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(74, 355);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(260, 40);
            this.btnRegistrar.TabIndex = 5;
            this.btnRegistrar.Text = "Iniciar Sesion";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // lblVolverLogin
            // 
            this.lblVolverLogin.AutoSize = true;
            this.lblVolverLogin.BackColor = System.Drawing.Color.Silver;
            this.lblVolverLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblVolverLogin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVolverLogin.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblVolverLogin.Location = new System.Drawing.Point(203, 292);
            this.lblVolverLogin.Name = "lblVolverLogin";
            this.lblVolverLogin.Size = new System.Drawing.Size(107, 17);
            this.lblVolverLogin.TabIndex = 7;
            this.lblVolverLogin.Text = "Inicia sesion aqui";
            this.lblVolverLogin.Click += new System.EventHandler(this.lblVolverLogin_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.Location = new System.Drawing.Point(93, 292);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(113, 17);
            this.label.TabIndex = 6;
            this.label.Text = "¿Ya tienes cuenta?";
            // 
            // txtNuevaContra
            // 
            this.txtNuevaContra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNuevaContra.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNuevaContra.ForeColor = System.Drawing.Color.Black;
            this.txtNuevaContra.Location = new System.Drawing.Point(74, 193);
            this.txtNuevaContra.Multiline = true;
            this.txtNuevaContra.Name = "txtNuevaContra";
            this.txtNuevaContra.Size = new System.Drawing.Size(260, 35);
            this.txtNuevaContra.TabIndex = 8;
            // 
            // FormRegistro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(404, 441);
            this.Controls.Add(this.txtNuevaContra);
            this.Controls.Add(this.lblVolverLogin);
            this.Controls.Add(this.label);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.txtContraConfi);
            this.Controls.Add(this.txtNuevoUsuario);
            this.Controls.Add(this.labelTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormRegistro";
            this.Text = "Registrate";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitulo;
        private System.Windows.Forms.TextBox txtContraConfi;
        private System.Windows.Forms.TextBox txtNuevoUsuario;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Label lblVolverLogin;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.TextBox txtNuevaContra;
    }
}