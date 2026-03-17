namespace doitgriptho
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblResultado = new Label();
            btnLimpiar = new Button();
            btnBorrar = new Button();
            btnGuardar = new Button();
            label5 = new Label();
            txtCantidad = new TextBox();
            label4 = new Label();
            txtPrecio = new TextBox();
            label3 = new Label();
            txtNombre = new TextBox();
            label2 = new Label();
            txtCódigo = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Azure;
            panel1.Controls.Add(lblResultado);
            panel1.Controls.Add(btnLimpiar);
            panel1.Controls.Add(btnBorrar);
            panel1.Controls.Add(btnGuardar);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtCantidad);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(txtPrecio);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtCódigo);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-3, -1);
            panel1.Name = "panel1";
            panel1.Size = new Size(806, 622);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(87, 425);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(38, 15);
            lblResultado.TabIndex = 13;
            lblResultado.Text = "label6";
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpiar.Location = new Point(546, 221);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(197, 44);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar todo";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBorrar.Location = new Point(570, 145);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(139, 48);
            btnBorrar.TabIndex = 11;
            btnBorrar.Text = "Borrar";
            btnBorrar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Microsoft YaHei", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(570, 71);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(139, 43);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(57, 292);
            label5.Name = "label5";
            label5.Size = new Size(0, 32);
            label5.TabIndex = 8;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(183, 233);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(140, 23);
            txtCantidad.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(59, 221);
            label4.Name = "label4";
            label4.Size = new Size(109, 32);
            label4.TabIndex = 6;
            label4.Text = "Cantidad";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(167, 159);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(156, 23);
            txtPrecio.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(69, 150);
            label3.Name = "label3";
            label3.Size = new Size(79, 32);
            label3.TabIndex = 4;
            label3.Text = "Precio";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(167, 91);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(156, 23);
            txtNombre.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(59, 91);
            label2.Name = "label2";
            label2.Size = new Size(102, 32);
            label2.TabIndex = 2;
            label2.Text = "Nombre";
            // 
            // txtCódigo
            // 
            txtCódigo.Location = new Point(164, 33);
            txtCódigo.Name = "txtCódigo";
            txtCódigo.Size = new Size(159, 23);
            txtCódigo.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(57, 24);
            label1.Name = "label1";
            label1.Size = new Size(91, 32);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 618);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label5;
        private TextBox txtCantidad;
        private Label label4;
        private TextBox txtPrecio;
        private Label label3;
        private TextBox txtNombre;
        private Label label2;
        private TextBox txtCódigo;
        private Label label1;
        private Button btnGuardar;
        private Button btnBorrar;
        private Button btnLimpiar;
        private Label lblResultado;
    }
}
