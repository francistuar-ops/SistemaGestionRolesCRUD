namespace SistemaGestion
{
    partial class FrmMenuPrincipal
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
            this.btnGestionUsuarios = new System.Windows.Forms.Button();
            this.bntGestionProductos = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGestionUsuarios
            // 
            this.btnGestionUsuarios.Location = new System.Drawing.Point(32, 34);
            this.btnGestionUsuarios.Name = "btnGestionUsuarios";
            this.btnGestionUsuarios.Size = new System.Drawing.Size(173, 33);
            this.btnGestionUsuarios.TabIndex = 0;
            this.btnGestionUsuarios.Tag = "Admin";
            this.btnGestionUsuarios.Text = "Gestion Usuarios";
            this.btnGestionUsuarios.UseVisualStyleBackColor = true;
            this.btnGestionUsuarios.Click += new System.EventHandler(this.btnGestionUsuarios_Click);
            // 
            // bntGestionProductos
            // 
            this.bntGestionProductos.Location = new System.Drawing.Point(12, 89);
            this.bntGestionProductos.Name = "bntGestionProductos";
            this.bntGestionProductos.Size = new System.Drawing.Size(222, 51);
            this.bntGestionProductos.TabIndex = 1;
            this.bntGestionProductos.Tag = "Admin,Operador";
            this.bntGestionProductos.Text = "Gestion Productos";
            this.bntGestionProductos.UseVisualStyleBackColor = true;
            this.bntGestionProductos.Click += new System.EventHandler(this.bntGestionProductos_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(32, 146);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(202, 56);
            this.button3.TabIndex = 2;
            this.button3.Text = "Gestion Proveedores";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(32, 223);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(183, 36);
            this.button4.TabIndex = 3;
            this.button4.Text = "Ver Reportes";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(18, 265);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(216, 68);
            this.button5.TabIndex = 4;
            this.button5.Text = "Configuracion";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.bntGestionProductos);
            this.Controls.Add(this.btnGestionUsuarios);
            this.Name = "FrmMenuPrincipal";
            this.Text = "FrmMenuPrincipal";
            this.Load += new System.EventHandler(this.FrmMenuPrincipal_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnGestionUsuarios;
        private System.Windows.Forms.Button bntGestionProductos;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
    }
}