using AgendaContactos.BLL;
using AgendaContactos.EL;
using System;
using System.Data;
using System.Windows.Forms;

namespace AgendaContactos.GUI
{
    public partial class MainForm : Form
    {
        private readonly ContactoBLL contactoBLL = new ContactoBLL();
        private int idSeleccionado = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            CargarContactos();
            Limpiar();
        }

        private void CargarContactos()
        {
            try
            {
                DataTable dt = contactoBLL.Listar();
                dgvContactos.DataSource = dt;

                if (dgvContactos.Columns["Id"] != null)
                    dgvContactos.Columns["Id"].Visible = false;

                dgvContactos.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar contactos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
            txtBuscar.Clear();
            dgvContactos.ClearSelection();
            txtNombre.Focus();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese el teléfono.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            return true;
        }

        private Contacto ObtenerContactoDesdeFormulario()
        {
            return new Contacto
            {
                Id = idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                Contacto contacto = ObtenerContactoDesdeFormulario();

                if (idSeleccionado == 0)
                {
                    contactoBLL.Guardar(contacto);
                    MessageBox.Show("Contacto guardado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    contactoBLL.Editar(contacto);
                    MessageBox.Show("Contacto actualizado correctamente.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarContactos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un contacto para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Desea eliminar el contacto seleccionado?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                contactoBLL.Eliminar(idSeleccionado);
                MessageBox.Show("Contacto eliminado correctamente.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarContactos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                dgvContactos.DataSource = string.IsNullOrWhiteSpace(txtBuscar.Text)
                    ? contactoBLL.Listar()
                    : contactoBLL.Buscar(txtBuscar.Text.Trim());

                if (dgvContactos.Columns["Id"] != null)
                    dgvContactos.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvContactos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvContactos.Rows.Count == 0)
                return;

            DataGridViewRow fila = dgvContactos.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? string.Empty;
            txtTelefono.Text = fila.Cells["Telefono"].Value?.ToString() ?? string.Empty;
            txtCorreo.Text = fila.Cells["Correo"].Value?.ToString() ?? string.Empty;
            txtDireccion.Text = fila.Cells["Direccion"].Value?.ToString() ?? string.Empty;
        }
    }
}
