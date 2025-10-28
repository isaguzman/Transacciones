namespace Transacciones
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            dgvProductos = new DataGridView();
            btnDescontinuar = new Button();
            txtCodigo = new TextBox();
            pictureBox1 = new PictureBox();
            btnSalir = new Button();
            btnAgregar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvProductos
            // 
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(59, 110);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(995, 374);
            dgvProductos.TabIndex = 5;
            // 
            // btnDescontinuar
            // 
            btnDescontinuar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDescontinuar.Location = new Point(420, 499);
            btnDescontinuar.Name = "btnDescontinuar";
            btnDescontinuar.Size = new Size(250, 48);
            btnDescontinuar.TabIndex = 2;
            btnDescontinuar.Text = "Descontinuar";
            btnDescontinuar.UseVisualStyleBackColor = true;
            btnDescontinuar.Click += btnDescontinuar_Click;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(182, 55);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(777, 27);
            txtCodigo.TabIndex = 0;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            txtCodigo.KeyUp += txtCodigo_KeyUp;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(59, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(85, 87);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btnSalir
            // 
            btnSalir.BackgroundImage = Properties.Resources.salir;
            btnSalir.Location = new Point(928, 498);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(52, 51);
            btnSalir.TabIndex = 3;
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.Location = new Point(997, 24);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(57, 51);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "➕";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(183, 20);
            label1.Name = "label1";
            label1.Size = new Size(167, 28);
            label1.TabIndex = 8;
            label1.Text = "Código de barras:";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSeaGreen;
            BackgroundImage = Properties.Resources.descarga;
            ClientSize = new Size(1109, 571);
            Controls.Add(label1);
            Controls.Add(btnAgregar);
            Controls.Add(btnSalir);
            Controls.Add(pictureBox1);
            Controls.Add(txtCodigo);
            Controls.Add(btnDescontinuar);
            Controls.Add(dgvProductos);
            Name = "Form2";
            Text = "Form2";
            FormClosed += Form2_FormClosed;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProductos;
        private Button btnDescontinuar;
        private TextBox textBox1;
        private TextBox txtCodigo;
        private PictureBox pictureBox1;
        private Button btnSalir;
        private Button btnAgregar;
        private Label label1;
    }
}