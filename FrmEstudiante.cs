using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmEstudiante : Form
    {
        NegocioEstudiante negocio = new NegocioEstudiante();
        NegocioArea negocioArea = new NegocioArea();

        int idEstudiante = 0;

        public FrmEstudiante()
        {
            InitializeComponent();
        }
      
        void CargarArea()
        {
            cbArea.DataSource = negocioArea.ListarAreas();
            cbArea.DisplayMember = "Nombre";
            cbArea.ValueMember = "id_Area";

            if (cbArea.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un área");
                return;
            }

        }

        void Limpiar()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            cbArea.SelectedIndex = -1;

            idEstudiante = 0;
            btnGuardar.Text = "Guardar"; // volver a modo Guardar
            btnGuardar.Enabled = true;
        }

        bool Validar()
        {
            if (txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese nombre");
                return false;
            }

            if (txtApellido.Text == "")
            {
                MessageBox.Show("Ingrese apellido");
                return false;
            }

            if (cbArea.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione área");
                return false;
            }

            return true;
        }
        private void FrmEstudiante_Load(object sender, EventArgs e)
        {
            CargarArea();
            CargarGrid();

        }

        private void CargarGrid()
        {
            var dt = negocio.ListarVista();
            MostrarDatos(dt);
        }

        private void MostrarDatos(DataTable dt)
        {
            if (dt == null)
                dt = new DataTable();

            dgvEstudiantes.DataSource = dt;

            dgvEstudiantes.ReadOnly = true;
            dgvEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvEstudiantes.ColumnHeadersDefaultCellStyle.BackColor = Color.MidnightBlue;
            dgvEstudiantes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEstudiantes.EnableHeadersVisualStyles = false;

            // Filas normales
            dgvEstudiantes.RowsDefaultCellStyle.BackColor = Color.White;
            dgvEstudiantes.RowsDefaultCellStyle.ForeColor = Color.Black;

            // Filas alternas (rayitas)
            dgvEstudiantes.AlternatingRowsDefaultCellStyle.BackColor = Color.LightSteelBlue;

            // Selección de fila
            dgvEstudiantes.DefaultCellStyle.SelectionBackColor = Color.SteelBlue;
            dgvEstudiantes.DefaultCellStyle.SelectionForeColor = Color.White;

            // Color de líneas de la tabla
            dgvEstudiantes.GridColor = Color.LightGray;

            // Fondo general
            dgvEstudiantes.BackgroundColor = Color.White;

            // Encabezados legibles (ajusta nombres de columna si difieren)
            if (dgvEstudiantes.Columns.Contains("id_Estudiante"))
                dgvEstudiantes.Columns["id_Estudiante"].HeaderText = "ID";
            if (dgvEstudiantes.Columns.Contains("Nombre"))
                dgvEstudiantes.Columns["Nombre"].HeaderText = "Nombre";
            if (dgvEstudiantes.Columns.Contains("Apellidos"))
                dgvEstudiantes.Columns["Apellidos"].HeaderText = "Apellidos";
            if (dgvEstudiantes.Columns.Contains("Direccion"))
                dgvEstudiantes.Columns["Direccion"].HeaderText = "Dirección";
            if (dgvEstudiantes.Columns.Contains("Telefono"))
                dgvEstudiantes.Columns["Telefono"].HeaderText = "Teléfono";
            if (dgvEstudiantes.Columns.Contains("Email"))
                dgvEstudiantes.Columns["Email"].HeaderText = "Email";
            if (dgvEstudiantes.Columns.Contains("id_Area"))
                dgvEstudiantes.Columns["id_Area"].HeaderText = "Área";
            if (dgvEstudiantes.Columns.Contains("Estado"))
                dgvEstudiantes.Columns["Estado"].HeaderText = "Estado";

            dgvEstudiantes.Refresh();
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            if (cbArea.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un área");
                return;
            }

            EstudianteView obj = new EstudianteView();

            obj.Nombre = txtNombre.Text;
            obj.Apellidos = txtApellido.Text;
            obj.Direccion = txtDireccion.Text;
            obj.Telefono = txtTelefono.Text;
            obj.Email = txtEmail.Text;
            obj.id_Area = cbArea.SelectedValue?.ToString(); 
            obj.Estado = true;

            if (idEstudiante == 0)
            {
                negocio.Insertar(obj);
                MessageBox.Show("Insertado");
            }
            else
            {
                obj.id_Estudiante = idEstudiante;
                negocio.Actualizar(obj);
                MessageBox.Show("Actualizado");
            }

            CargarGrid();
            Limpiar();

        }


        private void dgvEstudiantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;


            if (e.ColumnIndex >= 0 && dgvEstudiantes.Columns[e.ColumnIndex].Name == "Estado")
            {
                var idCell = dgvEstudiantes.Rows[e.RowIndex].Cells["id_Estudiante"].Value;
                if (idCell == null || idCell == DBNull.Value) return;

                int id = Convert.ToInt32(idCell);
                var estadoCell = dgvEstudiantes.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                bool current = false;
                if (estadoCell != null && estadoCell != DBNull.Value)
                    current = Convert.ToBoolean(estadoCell);

                bool nuevo = !current;

                negocio.CambiarEstado(id, nuevo);

                CargarGrid(); 
                return;
            }

            if (dgvEstudiantes.CurrentRow == null) return;

            var drv = dgvEstudiantes.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                var row = drv.Row;
                if (row.Table.Columns.Contains("id_Estudiante") && row["id_Estudiante"] != DBNull.Value)
                    idEstudiante = Convert.ToInt32(row["id_Estudiante"]);
                else
                    idEstudiante = 0;

                txtNombre.Text = row.Table.Columns.Contains("Nombre") && row["Nombre"] != DBNull.Value ? row["Nombre"].ToString() : string.Empty;
                txtApellido.Text = row.Table.Columns.Contains("Apellidos") && row["Apellidos"] != DBNull.Value ? row["Apellidos"].ToString() : string.Empty;
                txtDireccion.Text = row.Table.Columns.Contains("Direccion") && row["Direccion"] != DBNull.Value ? row["Direccion"].ToString() : string.Empty;
                txtTelefono.Text = row.Table.Columns.Contains("Telefono") && row["Telefono"] != DBNull.Value ? row["Telefono"].ToString() : string.Empty;
                txtEmail.Text = row.Table.Columns.Contains("Email") && row["Email"] != DBNull.Value ? row["Email"].ToString() : string.Empty;

                if (row.Table.Columns.Contains("id_Area") && row["id_Area"] != DBNull.Value)
                {
                    cbArea.SelectedValue = Convert.ToInt32(row["id_Area"]);
                }
                else
                {
                    cbArea.SelectedIndex = -1;
                }

                btnGuardar.Text = "Actualizar";
                btnGuardar.Enabled = true;
                return;
            }
            
}
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idEstudiante == 0)
            {
                MessageBox.Show("Seleccione un estudiante");
                return;
            }

            negocio.Eliminar(idEstudiante);
            MessageBox.Show("Estudiante eliminado");

            CargarGrid();
            Limpiar();
        }


        private void cbArea_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string texto = txtBuscar.Text.Trim();
                if (string.IsNullOrEmpty(texto))
                {
                    CargarGrid();
                    return;
                }

                var dt = dgvEstudiantes.DataSource as DataTable;
                if (dt == null)
                {
                    CargarGrid();
                    dt = dgvEstudiantes.DataSource as DataTable;
                    if (dt == null) return;
                }

                var columnas = new[] { "Nombre", "Apellidos", "Direccion", "Telefono", "Email" };
                var condiciones = new List<string>();
                var textoEscapado = texto.Replace("'", "''"); 

                foreach (var col in columnas)
                {
                    if (dt.Columns.Contains(col))
                        condiciones.Add($"Convert([{col}], 'System.String') LIKE '%{textoEscapado}%'");
                }

                if (condiciones.Count == 0)
                {
                    return;
                }

                string filtro = string.Join(" OR ", condiciones);

                var dv = new DataView(dt) { RowFilter = filtro };

                MostrarDatos(dv.ToTable());

                if (dgvEstudiantes.Rows.Count > 0)
                    dgvEstudiantes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message);
            }
        }
        private void ActivarControles(bool activar)
        {
            txtNombre.Enabled = activar;
            txtApellido.Enabled = activar;
            txtDireccion.Enabled = activar;
            txtTelefono.Enabled = activar;
            txtEmail.Enabled = activar;
            cbArea.Enabled = activar;
            btnGuardar.Enabled = activar;
            btnLimpiar.Enabled = activar;
            btnEliminar.Enabled = activar;
        }

 
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAsignarMateria_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow != null)
            {
                int idEstudiante = Convert.ToInt32(dgvEstudiantes.CurrentRow.Cells["id_Estudiante"].Value);
                string nombre = dgvEstudiantes.CurrentRow.Cells["Nombre"].Value.ToString();
                string apellido = dgvEstudiantes.CurrentRow.Cells["Apellidos"].Value.ToString();
                string area = dgvEstudiantes.CurrentRow.Cells["Area"].Value.ToString();

                FrmAsignarMateria frm = new FrmAsignarMateria(
                    idEstudiante,
                    nombre + " " + apellido,
                    area
                );

                frm.ShowDialog(); // abre el form de estudiante materia
            }
            else
            {
                MessageBox.Show("Seleccione un estudiante primero.");
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow != null)
            {
                int idEstudiante = Convert.ToInt32(
        dgvEstudiantes.CurrentRow.Cells["id_Estudiante"].Value);

                FrmReporte frm = new FrmReporte(idEstudiante);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Seleccione un estudiante");
            }
        }

    }
}

