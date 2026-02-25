using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using CapaDatos;

namespace CapaPresentacion
{
    public partial class FrmReporte : Form
    {
        int _idEstudiante;

        private void CargarReporte()
        {
            EstudianteMateriaDAL dal = new EstudianteMateriaDAL();
            DataTable dt = dal.ObtenerMateriasPorEstudiante(_idEstudiante);

            reportViewer1.LocalReport.DataSources.Clear();

            ReportDataSource rds = new ReportDataSource(
                "DataSet1", dt);

            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }

        private void FrmReporte_Load(object sender, EventArgs e)
        {
            CargarReporte();

        }

        public FrmReporte(int idEstudiante)
        {
            InitializeComponent();
            _idEstudiante = idEstudiante;
        }
    }
}
