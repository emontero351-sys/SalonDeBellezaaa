namespace SalonDeBellezaaa
{
    partial class Form1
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
            this.btnconexion = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btndetalle = new System.Windows.Forms.Button();
            this.btncita = new System.Windows.Forms.Button();
            this.btnempleado = new System.Windows.Forms.Button();
            this.backgroundWorker2 = new System.ComponentModel.BackgroundWorker();
            this.SuspendLayout();
            // 
            // btnconexion
            // 
            this.btnconexion.Location = new System.Drawing.Point(723, 12);
            this.btnconexion.Name = "btnconexion";
            this.btnconexion.Size = new System.Drawing.Size(75, 23);
            this.btnconexion.TabIndex = 0;
            this.btnconexion.Text = "conexion";
            this.btnconexion.UseVisualStyleBackColor = true;
            this.btnconexion.Click += new System.EventHandler(this.btnconexion_Click);
            // 
            // btndetalle
            // 
            this.btndetalle.Location = new System.Drawing.Point(693, 178);
            this.btndetalle.Name = "btndetalle";
            this.btndetalle.Size = new System.Drawing.Size(95, 23);
            this.btndetalle.TabIndex = 4;
            this.btndetalle.Text = "detalle";
            this.btndetalle.UseVisualStyleBackColor = true;
            // 
            // btncita
            // 
            this.btncita.Location = new System.Drawing.Point(693, 127);
            this.btncita.Name = "btncita";
            this.btncita.Size = new System.Drawing.Size(95, 23);
            this.btncita.TabIndex = 5;
            this.btncita.Text = "cita";
            this.btncita.UseVisualStyleBackColor = true;
            // 
            // btnempleado
            // 
            this.btnempleado.Location = new System.Drawing.Point(693, 72);
            this.btnempleado.Name = "btnempleado";
            this.btnempleado.Size = new System.Drawing.Size(95, 23);
            this.btnempleado.TabIndex = 6;
            this.btnempleado.Text = "empleado";
            this.btnempleado.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnempleado);
            this.Controls.Add(this.btncita);
            this.Controls.Add(this.btndetalle);
            this.Controls.Add(this.btnconexion);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnconexion;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button btndetalle;
        private System.Windows.Forms.Button btncita;
        private System.Windows.Forms.Button btnempleado;
        private System.ComponentModel.BackgroundWorker backgroundWorker2;
    }
}

