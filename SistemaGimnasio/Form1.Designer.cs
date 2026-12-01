namespace SistemaGimnasio
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnEntrenadores = new System.Windows.Forms.Button();
            this.btnAsignaciones = new System.Windows.Forms.Button();
            this.btnEvaluaciones = new System.Windows.Forms.Button();
            this.btnRutinas = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(287, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(256, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sistema de Gestión de Gimnasio";
            // 
            // btnClientes
            // 
            this.btnClientes.Location = new System.Drawing.Point(12, 67);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(127, 23);
            this.btnClientes.TabIndex = 1;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = true;
            this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
            // 
            // btnEntrenadores
            // 
            this.btnEntrenadores.Location = new System.Drawing.Point(12, 96);
            this.btnEntrenadores.Name = "btnEntrenadores";
            this.btnEntrenadores.Size = new System.Drawing.Size(127, 23);
            this.btnEntrenadores.TabIndex = 2;
            this.btnEntrenadores.Text = "Entrenadores";
            this.btnEntrenadores.UseVisualStyleBackColor = true;
            this.btnEntrenadores.Click += new System.EventHandler(this.btnEntrenadores_Click);
            // 
            // btnAsignaciones
            // 
            this.btnAsignaciones.Location = new System.Drawing.Point(12, 125);
            this.btnAsignaciones.Name = "btnAsignaciones";
            this.btnAsignaciones.Size = new System.Drawing.Size(127, 23);
            this.btnAsignaciones.TabIndex = 4;
            this.btnAsignaciones.Text = "Asignaciones";
            this.btnAsignaciones.UseVisualStyleBackColor = true;
            this.btnAsignaciones.Click += new System.EventHandler(this.btnAsignaciones_Click);
            // 
            // btnEvaluaciones
            // 
            this.btnEvaluaciones.Location = new System.Drawing.Point(12, 154);
            this.btnEvaluaciones.Name = "btnEvaluaciones";
            this.btnEvaluaciones.Size = new System.Drawing.Size(127, 23);
            this.btnEvaluaciones.TabIndex = 5;
            this.btnEvaluaciones.Text = "Evaluaciones físicas";
            this.btnEvaluaciones.UseVisualStyleBackColor = true;
            this.btnEvaluaciones.Click += new System.EventHandler(this.btnEvaluaciones_Click);
            // 
            // btnRutinas
            // 
            this.btnRutinas.Location = new System.Drawing.Point(12, 183);
            this.btnRutinas.Name = "btnRutinas";
            this.btnRutinas.Size = new System.Drawing.Size(127, 23);
            this.btnRutinas.TabIndex = 6;
            this.btnRutinas.Text = "Rutinas";
            this.btnRutinas.UseVisualStyleBackColor = true;
            this.btnRutinas.Click += new System.EventHandler(this.btnRutinas_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRutinas);
            this.Controls.Add(this.btnEvaluaciones);
            this.Controls.Add(this.btnAsignaciones);
            this.Controls.Add(this.btnEntrenadores);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnEntrenadores;
        private System.Windows.Forms.Button btnAsignaciones;
        private System.Windows.Forms.Button btnEvaluaciones;
        private System.Windows.Forms.Button btnRutinas;
    }
}

