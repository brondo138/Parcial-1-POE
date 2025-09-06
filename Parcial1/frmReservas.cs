/*
Autor: Alex Francisco Lovos Argueta (u20241471)
Autoevaluación: 10/10
Descripción: Parcial 1
Motivo: Cumplo todas las indicaciones (Validaciones, DataGridView e hice el bonus extra). 
Bonus: Deshabilite el boton agregar mientras los campos no esten llenos ademas de que el dui tenga el formato 00000000-0.
Fecha: 5 de septiembre del 2025
*/

namespace Parcial1
{
    public partial class frmReservas : Form
    {
        public frmReservas()
        {
            InitializeComponent();

            dgvReservas.Columns.Add("Nombre", "Nombre");
            dgvReservas.Columns.Add("DUI", "DUI");
            dgvReservas.Columns.Add("Categoria", "Categoria");
            dgvReservas.Columns.Add("Pelicula", "Pelicula");

            //Ajuste de filas automatico
            dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != (char)32)
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten letras", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtDUI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (char.IsDigit(e.KeyChar))
            {
                if (txtDUI.Text.Length == 8)
                {
                    txtDUI.Text += "-";
                    txtDUI.SelectionStart = txtDUI.Text.Length;
                }
            }

            if (txtDUI.Text.Length == 10 && e.KeyChar != (char)8)
            {
                e.Handled = true;
                MessageBox.Show("El DUI debe tener el formato 00000000-0", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void validarCampos()
        {
            if (txtNombre.Text.Trim() != "" && txtDUI.Text.Trim() != "" && txtDUI.Text.Length == 10 && cmbCategoria.SelectedIndex >= 0 && cmbPelicula.SelectedIndex >= 0)
            {
                btnAgregar.Enabled = true;
            }
            else
            {
                btnAgregar.Enabled = false;
            }
        }

        private void frmReservas_Load(object sender, EventArgs e)
        {
            cmbCategoria.Items.Add("Infantil");
            cmbCategoria.Items.Add("Comedia");
            cmbCategoria.Items.Add("Anime");
            cmbCategoria.Items.Add("Terror");
            cmbCategoria.Items.Add("Musica");
            cmbCategoria.SelectedIndex = -1;

            txtNombre.Clear();
            txtDUI.Clear();

            validarCampos();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() != "" && txtDUI.Text.Trim() != "" && txtDUI.Text.Length == 10 && cmbCategoria.SelectedIndex >= 0 && cmbPelicula.SelectedIndex >= 0)
            {
                dgvReservas.Rows.Add(txtNombre.Text.Trim(), txtDUI.Text.Trim(), cmbCategoria.SelectedItem.ToString(), cmbPelicula.SelectedItem.ToString());
                cmbCategoria.SelectedIndex = -1;
                txtNombre.Clear();
                txtDUI.Clear();
                MessageBox.Show("Reserva agregada con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Por favor complete todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategoria.SelectedIndex < 0 || cmbCategoria.SelectedItem == null)
            {
                cmbPelicula.Items.Clear();
                cmbPelicula.SelectedIndex = -1;
                validarCampos();
                return;
            }
            string categoria = cmbCategoria.SelectedItem.ToString();

            cmbPelicula.Items.Clear();
            cmbPelicula.SelectedIndex = -1;

            if (categoria == "Infantil")
            {
                cmbPelicula.Items.Clear();
                cmbPelicula.Items.Add("Los tipos Malos 2");
                cmbPelicula.Items.Add("Toy Story (Reestreno)");
            }
            else if (categoria == "Comedia")
            {
                cmbPelicula.Items.Clear();
                cmbPelicula.Items.Add("Otro viernes de loco");
                cmbPelicula.Items.Add("Una pelicula de Minecraft");

            }
            else if (categoria == "Anime")
            {
                cmbPelicula.Items.Clear();
                cmbPelicula.Items.Add("El viaje de Chihiro");
                cmbPelicula.Items.Add("Demon Slayer Castillo Infinito");
            }
            else if (categoria == "Terror")
            {
                cmbPelicula.Items.Clear();
                cmbPelicula.Items.Add("El Conjuro 4: Ultimos ritos");
                cmbPelicula.Items.Add("Beezel");
            }
            else if (categoria == "Musica")
            {
                cmbPelicula.Items.Clear();
                cmbPelicula.Items.Add("BTS 2016 Epilogue Remastered");
                cmbPelicula.Items.Add("BTS 2017 The Wings The Final");
                cmbPelicula.Items.Add("BTS 2019 Speak Yourself");
            }

            validarCampos();
        }

        private void cmbPelicula_SelectedIndexChanged(object sender, EventArgs e)
        {
            validarCampos();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            validarCampos();
        }

        private void txtDUI_TextChanged(object sender, EventArgs e)
        {
            validarCampos();
        }
    }
}
