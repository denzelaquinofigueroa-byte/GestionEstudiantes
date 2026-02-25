using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.MonthCalendar;
namespace CapaPresentacion
{
    public partial class FrmAsignarMateria : Form
    {
        int idEstudiante;
        EstudianteMateriaBLL bll = new EstudianteMateriaBLL();


        public FrmAsignarMateria(int idEst, string nombre, string area)
        {
            InitializeComponent();
            idEstudiante = idEst;
            txtEstudiante.Text = nombre;
            txtArea.Text = area;
        }

        private void btnAsignar_Click(object sender, EventArgs e)
        {
            if (dgvMateriasProfesores.CurrentRow != null)
            {
                EstudianteMateria em = new EstudianteMateria()
                {
                    IdEstudiante = idEstudiante,
                    IdMateria = Convert.ToInt32(dgvMateriasProfesores.CurrentRow.Cells["id_Materia"].Value),
                    IdProfesor = Convert.ToInt32(dgvMateriasProfesores.CurrentRow.Cells["id_Profesor"].Value)
                };

                bll.AsignarMateria(em);

                MessageBox.Show("Materia asignada");
            }
        }
        private void FrmAsignarMateria_Load(object sender, EventArgs e)
        {
            dgvMateriasProfesores.DataSource = bll.MostrarMateriasProfesores();

            dgvMateriasProfesores.Columns["id_Materia"].Visible = false;
            dgvMateriasProfesores.Columns["id_Profesor"].Visible = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
