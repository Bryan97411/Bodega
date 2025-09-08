using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsEF6Demo.Data;
using WinFormsEF6Demo.Models;

namespace WinFormsEF6Demo.Forms
{
    public partial class Bodega : Form
    {
        private int? _idSeleccionado = null;

        public Bodega()
        {
            InitializeComponent();
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            using (var db = new AppDb())
            {
                dgvClientes.DataSource = db.Bodegas
                    .OrderBy(c => c.Descripcion)
                    .Select(c => new
                    {
                        c.ProductoId,
                        c.Descripcion,
                        c.Ubicacion,
                        c.Responsable

                    })
                    .ToList();
            }
            dgvClientes.ClearSelection();
            _idSeleccionado = null;
        }

        private void LimpiarFormulario()
        {
            txtNombre.Text = "";
            txtUbicacion.Text = "";
            errorProvider1.SetError(txtNombre, "");
            errorProvider1.SetError(txtUbicacion, "");
            _idSeleccionado = null;
        }

        private bool ValidarFormulario()
        {
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Descripción es obligatoria");
                ok = false;
            }
            else errorProvider1.SetError(txtNombre, "");

            return ok;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            using (var db = new AppDb())
            {
                if (_idSeleccionado == null)
                {
                    var bodega = new BODEGA
                    {
                        Descripcion = txtNombre.Text.Trim(),
                        Ubicacion = txtUbicacion.Text.Trim(),
                        Responsable = txtResponsable.Text.Trim(),
                    };
                    db.Bodegas.Add(bodega);
                }
                else
                {
                    var bodega = db.Bodegas.Find(_idSeleccionado.Value);
                    if (bodega == null) return;
                    bodega.Descripcion = txtNombre.Text.Trim();
                    bodega.Ubicacion = txtUbicacion.Text.Trim();
                    bodega.Ubicacion = txtResponsable.Text.Trim();
                }
                db.SaveChanges();
            }

            CargarDatos();
            LimpiarFormulario();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un registro de la lista.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtNombre.Focus();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un registro para eliminar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var r = MessageBox.Show("¿Eliminar el registro seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            using (var db = new AppDb())
            {
                var bodega = db.Bodegas.Find(_idSeleccionado.Value);
                if (bodega != null)
                {
                    db.Bodegas.Remove(bodega);
                    db.SaveChanges();
                }
            }
            CargarDatos();
            LimpiarFormulario();
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null || dgvClientes.CurrentRow.Index < 0)
                return;

            var row = dgvClientes.CurrentRow;
            if (row.Cells["ProductoId"] == null) return;

            _idSeleccionado = (int?)row.Cells["ProductoId"].Value;
            if (_idSeleccionado == null) return;

            // cargar campos
            txtNombre.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
            txtUbicacion.Text = row.Cells["Ubicacion"].Value?.ToString() ?? "";
        }
    }
}

