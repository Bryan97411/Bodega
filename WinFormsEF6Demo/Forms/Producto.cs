using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsEF6Demo.Data;
using WinFormsEF6Demo.Models;


namespace WinFormsEF6Demo.Forms
{
    public partial class Producto : Form
    {
        private int? _idSeleccionado = null;
        private ErrorProvider errorProvider1;

        public Producto()
        {
            InitializeComponent();

            // Inicialización manual del ErrorProvider
            errorProvider1 = new ErrorProvider();
            errorProvider1.ContainerControl = this;
        }

        private void CargarDatos()
        {
            using (var db = new AppDb())
            {
                dgvProducto1.DataSource = db.Productos
                    .OrderBy(pr => pr.Descripcion)
                    .Select(pr => new
                    {
                        pr.ProductoId,
                        pr.Descripcion,
                        pr.Estado,
                        pr.PVP,
                        pr.IVA
                    })
                    .ToList();
            }
            dgvProducto1.ClearSelection();
            _idSeleccionado = null;
        }

        private bool ValidarFormulario()
        {
            bool ok = true;

            if (string.IsNullOrWhiteSpace(txtDescripcionp.Text))
            {
                errorProvider1.SetError(txtDescripcionp, "La descripción es obligatoria");
                ok = false;
            }
            else errorProvider1.SetError(txtDescripcionp, "");

            if (string.IsNullOrWhiteSpace(txtEstadop.Text) || txtEstadop.Text.Length != 1)
            {
                errorProvider1.SetError(txtEstadop, "El estado debe tener 1 carácter");
                ok = false;
            }
            else errorProvider1.SetError(txtEstadop, "");

            // Validar PVP como decimal
            if (!string.IsNullOrWhiteSpace(numPvp.Text) && !decimal.TryParse(numPvp.Text, out _))
            {
                errorProvider1.SetError(numPvp, "PVP debe ser un número válido");
                ok = false;
            }
            else errorProvider1.SetError(numPvp, "");

            // Validar IVA como entero
            if (!string.IsNullOrWhiteSpace(numIva.Text) && !int.TryParse(numIva.Text, out _))
            {
                errorProvider1.SetError(numIva, "IVA debe ser un número entero válido");
                ok = false;
            }
            else errorProvider1.SetError(numIva, "");

            return ok;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtDescripcionp.Focus();
        }

        private void LimpiarFormulario()
        {
            txtDescripcionp.Text = "";
            txtEstadop.Text = "";
            numPvp.Text = "";
            numIva.Text = "";
            errorProvider1.Clear();
            _idSeleccionado = null;
            dgvProducto1.ClearSelection();
        }

        private void btnGuardarP_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            using (var db = new AppDb())
            {
                if (_idSeleccionado == null)  // NUEVO
                {
                    var prod = new PRODUCTO
                    {
                        Descripcion = txtDescripcionp.Text.Trim(),
                        Estado = txtEstadop.Text.Trim(),
                        PVP = decimal.Parse(numPvp.Text.Trim()),
                        IVA = int.Parse(numIva.Text.Trim())
                    };
                    db.Productos.Add(prod);
                }
                else  // EDITAR
                {
                    var prod = db.Productos.Find(_idSeleccionado.Value);
                    if (prod == null) return;

                    prod.Descripcion = txtDescripcionp.Text.Trim();
                    prod.Estado = txtEstadop.Text.Trim();
                    prod.PVP = decimal.Parse(numPvp.Text.Trim());
                    prod.IVA = int.Parse(numIva.Text.Trim());
                }

                db.SaveChanges();
            }

            CargarDatos();
            LimpiarFormulario();
        }

        private void btnEditarP_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtDescripcionp.Focus();
        }

        private void btnEliminarP_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var r = MessageBox.Show("¿Eliminar el producto seleccionado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            using (var db = new AppDb())
            {
                var prod = db.Productos.Find(_idSeleccionado.Value);
                if (prod != null)
                {
                    db.Productos.Remove(prod);
                    db.SaveChanges();
                }
            }
            CargarDatos();
            LimpiarFormulario();
        }

        private void dgvProducto1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducto1.CurrentRow == null || dgvProducto1.CurrentRow.Index < 0)
                return;

            var row = dgvProducto1.CurrentRow;
            if (row.Cells["ProductoId"].Value == null) return;

            _idSeleccionado = Convert.ToInt32(row.Cells["ProductoId"].Value);

            // cargar campos
            txtDescripcionp.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
            txtEstadop.Text = row.Cells["ESTADO"].Value?.ToString() ?? "";
            numPvp.Text = row.Cells["PVP"].Value?.ToString() ?? "";
            numIva.Text = row.Cells["IVA"].Value?.ToString() ?? "";
        }




        private void dgvProducto1_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducto1.CurrentRow == null || dgvProducto1.CurrentRow.Index < 0)
                return;

            var row = dgvProducto1.CurrentRow;
            if (row.Cells["ProductoId"] == null) return;

            _idSeleccionado = (int?)row.Cells["ProductoId"].Value;
            if (_idSeleccionado == null) return;

            // cargar campos
            txtDescripcionp.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
            txtEstadop.Text = row.Cells["Estado"].Value?.ToString() ?? "";
            numPvp.Text = row.Cells["PVP"].Value?.ToString() ?? "";
            numIva.Text = row.Cells["IVA"].Value?.ToString() ?? "";
        }
    }
}
