namespace Lista_Enlazada_Circular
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
            this.buttonVerLista = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textNuevo = new System.Windows.Forms.TextBox();
            this.textModifica = new System.Windows.Forms.TextBox();
            this.buttonFinal = new System.Windows.Forms.Button();
            this.buttonInicio = new System.Windows.Forms.Button();
            this.buttonBuscar = new System.Windows.Forms.Button();
            this.buttonEliminar = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonVerLista
            // 
            this.buttonVerLista.Location = new System.Drawing.Point(63, 46);
            this.buttonVerLista.Name = "buttonVerLista";
            this.buttonVerLista.Size = new System.Drawing.Size(75, 23);
            this.buttonVerLista.TabIndex = 0;
            this.buttonVerLista.Text = "Ver Lista";
            this.buttonVerLista.UseVisualStyleBackColor = true;
            this.buttonVerLista.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(63, 92);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(134, 316);
            this.listBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(434, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nuevo";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(601, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Modifica";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textNuevo
            // 
            this.textNuevo.Location = new System.Drawing.Point(437, 49);
            this.textNuevo.Name = "textNuevo";
            this.textNuevo.Size = new System.Drawing.Size(100, 20);
            this.textNuevo.TabIndex = 4;
            this.textNuevo.TextChanged += new System.EventHandler(this.textNuevo_TextChanged);
            // 
            // textModifica
            // 
            this.textModifica.Location = new System.Drawing.Point(604, 49);
            this.textModifica.Name = "textModifica";
            this.textModifica.Size = new System.Drawing.Size(100, 20);
            this.textModifica.TabIndex = 5;
            this.textModifica.TextChanged += new System.EventHandler(this.textModifica_TextChanged);
            // 
            // buttonFinal
            // 
            this.buttonFinal.Location = new System.Drawing.Point(232, 92);
            this.buttonFinal.Name = "buttonFinal";
            this.buttonFinal.Size = new System.Drawing.Size(130, 24);
            this.buttonFinal.TabIndex = 6;
            this.buttonFinal.Text = "Adicionar final";
            this.buttonFinal.UseVisualStyleBackColor = true;
            this.buttonFinal.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // buttonInicio
            // 
            this.buttonInicio.Location = new System.Drawing.Point(232, 131);
            this.buttonInicio.Name = "buttonInicio";
            this.buttonInicio.Size = new System.Drawing.Size(130, 23);
            this.buttonInicio.TabIndex = 7;
            this.buttonInicio.Text = "Adicionar inicio";
            this.buttonInicio.UseVisualStyleBackColor = true;
            this.buttonInicio.Click += new System.EventHandler(this.buttonInicio_Click);
            // 
            // buttonBuscar
            // 
            this.buttonBuscar.Location = new System.Drawing.Point(232, 171);
            this.buttonBuscar.Name = "buttonBuscar";
            this.buttonBuscar.Size = new System.Drawing.Size(130, 23);
            this.buttonBuscar.TabIndex = 8;
            this.buttonBuscar.Text = "Buscar";
            this.buttonBuscar.UseVisualStyleBackColor = true;
            this.buttonBuscar.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // buttonEliminar
            // 
            this.buttonEliminar.Location = new System.Drawing.Point(232, 211);
            this.buttonEliminar.Name = "buttonEliminar";
            this.buttonEliminar.Size = new System.Drawing.Size(130, 23);
            this.buttonEliminar.TabIndex = 9;
            this.buttonEliminar.Text = "Eliminar";
            this.buttonEliminar.UseVisualStyleBackColor = true;
            this.buttonEliminar.Click += new System.EventHandler(this.buttonEliminar_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(232, 252);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(130, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "Modificar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_3);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.buttonEliminar);
            this.Controls.Add(this.buttonBuscar);
            this.Controls.Add(this.buttonInicio);
            this.Controls.Add(this.buttonFinal);
            this.Controls.Add(this.textModifica);
            this.Controls.Add(this.textNuevo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.buttonVerLista);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonVerLista;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textNuevo;
        private System.Windows.Forms.TextBox textModifica;
        private System.Windows.Forms.Button buttonFinal;
        private System.Windows.Forms.Button buttonInicio;
        private System.Windows.Forms.Button buttonBuscar;
        private System.Windows.Forms.Button buttonEliminar;
        private System.Windows.Forms.Button button1;
    }
}

