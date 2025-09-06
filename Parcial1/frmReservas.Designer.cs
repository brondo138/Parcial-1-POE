namespace Parcial1
{
    partial class frmReservas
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
            fileSystemWatcher1 = new FileSystemWatcher();
            lblNombre = new Label();
            txtNombre = new TextBox();
            txtDUI = new TextBox();
            lblDUI = new Label();
            lblPelicula = new Label();
            lblCategoria = new Label();
            cmbCategoria = new ComboBox();
            cmbPelicula = new ComboBox();
            btnAgregar = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            dgvReservas = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(19, 12);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(83, 9);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(185, 23);
            txtNombre.TabIndex = 1;
            txtNombre.TextChanged += txtNombre_TextChanged;
            txtNombre.KeyPress += txtNombre_KeyPress;
            // 
            // txtDUI
            // 
            txtDUI.Location = new Point(361, 9);
            txtDUI.Name = "txtDUI";
            txtDUI.Size = new Size(185, 23);
            txtDUI.TabIndex = 3;
            txtDUI.TextChanged += txtDUI_TextChanged;
            txtDUI.KeyPress += txtDUI_KeyPress;
            // 
            // lblDUI
            // 
            lblDUI.AutoSize = true;
            lblDUI.Location = new Point(297, 12);
            lblDUI.Name = "lblDUI";
            lblDUI.Size = new Size(29, 15);
            lblDUI.TabIndex = 2;
            lblDUI.Text = "DUI:";
            // 
            // lblPelicula
            // 
            lblPelicula.AutoSize = true;
            lblPelicula.Location = new Point(297, 51);
            lblPelicula.Name = "lblPelicula";
            lblPelicula.Size = new Size(48, 15);
            lblPelicula.TabIndex = 5;
            lblPelicula.Text = "Pelicula";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(19, 51);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(58, 15);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoria";
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(83, 48);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(185, 23);
            cmbCategoria.TabIndex = 6;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // cmbPelicula
            // 
            cmbPelicula.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPelicula.FormattingEnabled = true;
            cmbPelicula.Location = new Point(361, 48);
            cmbPelicula.Name = "cmbPelicula";
            cmbPelicula.Size = new Size(185, 23);
            cmbPelicula.TabIndex = 7;
            cmbPelicula.SelectedIndexChanged += cmbPelicula_SelectedIndexChanged;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(240, 116);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(86, 28);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(dgvReservas, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 41.17647F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 58.82353F));
            tableLayoutPanel1.Size = new Size(573, 557);
            tableLayoutPanel1.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAgregar);
            panel1.Controls.Add(txtNombre);
            panel1.Controls.Add(lblNombre);
            panel1.Controls.Add(cmbPelicula);
            panel1.Controls.Add(lblDUI);
            panel1.Controls.Add(cmbCategoria);
            panel1.Controls.Add(txtDUI);
            panel1.Controls.Add(lblPelicula);
            panel1.Controls.Add(lblCategoria);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(567, 223);
            panel1.TabIndex = 0;
            // 
            // dgvReservas
            // 
            dgvReservas.AllowUserToDeleteRows = false;
            dgvReservas.BackgroundColor = Color.White;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Dock = DockStyle.Fill;
            dgvReservas.Location = new Point(3, 232);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.ReadOnly = true;
            dgvReservas.Size = new Size(567, 322);
            dgvReservas.TabIndex = 1;
            // 
            // frmReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 557);
            Controls.Add(tableLayoutPanel1);
            MaximizeBox = false;
            Name = "frmReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crear Reservas";
            Load += frmReservas_Load;
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FileSystemWatcher fileSystemWatcher1;
        private Label lblNombre;
        private TextBox txtNombre;
        private TextBox txtDUI;
        private Label lblDUI;
        private Label lblPelicula;
        private Label lblCategoria;
        private ComboBox cmbPelicula;
        private ComboBox cmbCategoria;
        private Button btnAgregar;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private DataGridView dgvReservas;
    }
}
