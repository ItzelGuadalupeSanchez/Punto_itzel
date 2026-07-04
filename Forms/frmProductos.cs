using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Punto.Forms
{
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
            CargarProductos();
        }
        private void CargarProductos()
        {
            using (MySqlConnection cn = Conexion.Instancia())
            {
                cn.Open();

                string sql = "SELECT * FROM productos";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProductos.DataSource = dt;
            }
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || txtPrecio.Text == "" || txtStock.Text == "")
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("El precio debe ser numérico.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("El stock debe ser numérico.");
                return;
            }

            try
            {
                using (MySqlConnection cn = Conexion.Instancia())
                {
                    cn.Open();

                    string sql = "INSERT INTO productos (codigo, descripcion, precio, stock) VALUES (@codigo, @descripcion, @precio, @stock)";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                    cmd.Parameters.AddWithValue("@descripcion", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Producto guardado correctamente.");
                    CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void gbBusqueda_Enter(object sender, System.EventArgs e)
        {

        }
        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvProductos.Rows[e.RowIndex].Cells["codigo"].Value.ToString();
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["descripcion"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["precio"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[e.RowIndex].Cells["stock"].Value.ToString();
            }
        }



        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || txtPrecio.Text == "" || txtStock.Text == "")
            {
                MessageBox.Show("Selecciona un producto y completa los campos.");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("El precio debe ser numérico.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("El stock debe ser numérico.");
                return;
            }

            try
            {
                using (MySqlConnection cn = Conexion.Instancia())
                {
                    cn.Open();

                    string sql = "UPDATE productos SET descripcion=@descripcion, precio=@precio, stock=@stock WHERE codigo=@codigo";

                    MySqlCommand cmd = new MySqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                    cmd.Parameters.AddWithValue("@descripcion", txtNombre.Text);
                    cmd.Parameters.AddWithValue("@precio", precio);
                    cmd.Parameters.AddWithValue("@stock", stock);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Producto actualizado correctamente.");
                    CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")
            {
                MessageBox.Show("Selecciona un producto para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection cn = Conexion.Instancia())
                    {
                        cn.Open();

                        string sql = "DELETE FROM productos WHERE codigo=@codigo";

                        MySqlCommand cmd = new MySqlCommand(sql, cn);
                        cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Producto eliminado correctamente.");
                        CargarProductos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();

            txtCodigo.Focus();
        }
    }
}
