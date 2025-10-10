using Newtonsoft.Json;
using NominaPractica2.Clases;
using NominaPractica2.Formularios;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Nomina
{
    public partial class Nomina : Form
    {
        List<string> columnas;
        private bool excelCargado = false;

        public Nomina()
        {
            InitializeComponent();
            columnas = new List<string>();
            columnas.Add("EE");
            columnas.Add("Nombre");
            columnas.Add("Apellido");
            columnas.Add("Rg. Hrs");
            columnas.Add("OT. Hrs.");
            columnas.Add("D Hrs.");
            columnas.Add("Total");
        }

        private void importarExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ofdExcel.ShowDialog() == DialogResult.OK)
            {
                string archivo = ofdExcel.FileName;
                CargarExcel(archivo);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tmrReloj_Tick(object sender, EventArgs e)
        {
            ttsHora.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void CargarExcel(string path)
        {
            DataTable dt = new DataTable();
            ExcelPackage.License.SetNonCommercialPersonal("Jose Luis Mota Espeleta");

            if (!Path.GetExtension(path).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Seleccionar un archivo valido");
                excelCargado = false;
                return;
            }

            using (var package = new ExcelPackage(new System.IO.FileInfo(path)))
            {
                if (package.Workbook.Worksheets.Count == 0)
                {
                    MessageBox.Show("El archivo de Excel no contiene hojas de trabajo");
                    excelCargado = false;
                    return; 
                }

                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                foreach (var col in columnas)
                {
                    dt.Columns.Add(col);
                }
                int rowCount = 0;
                for (int i = 3; i < worksheet.Dimension.End.Row; i++)
                {
                    if (worksheet.Cells[i, 1].Text == "")
                        break;
                    else
                        rowCount = rowCount + 1;
                }
                rowCount = rowCount + 3;
                for (int i = 3; i < rowCount; i++)
                {
                    DataRow row = dt.NewRow();
                    for (int j = 1; j < dt.Columns.Count + 1; j++)
                    {
                        if (worksheet.Cells[i, j].Text == "")
                            break;
                        row[j - 1] = worksheet.Cells[i, j].Text;
                        if (j == 2)
                        {
                            string[] partes = SepararNombre(worksheet.Cells[i, j].Text);
                            row[1] = partes[1];
                            row[2] = partes[0];
                            j++;
                        }
                    }
                    dt.Rows.Add(row);
                }
            }
            dgvInformacion.Rows.Add(dt.Rows.Count);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    dgvInformacion.Rows[i].Cells[j].Value = dt.Rows[i][j].ToString();
                }
            }
            excelCargado = true;
        }

        private string[] SepararNombre(string nombreCompleto)
        {
            string[] partes = nombreCompleto.Split(',');
            if (partes.Length >= 2)
            {
                string apellido = partes[0];
                string nombre = partes[1];
                partes[1] = nombre.Trim();
            }
            return partes;
        }

        private void ActualizarTotales()
        {
            string path = "valores_horas.json";
            decimal valorRegular = 0, valorOvertime = 0, valorDouble = 0;

            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);

                var valores = JsonConvert.DeserializeObject<HorasEmpleado>(json);
                valorRegular = valores?.ValorRegular ?? 0;
                valorOvertime = valores?.ValorOvertime ?? 0;
                valorDouble = valores?.ValorDouble ?? 0;
            }

            //Recorre todas las filas del dgv
            foreach (DataGridViewRow row in dgvInformacion.Rows)
            {
                if (row.IsNewRow) continue;

                decimal horasReg = 0, horasOT = 0, horasD = 0;

                decimal.TryParse(row.Cells["Column4"].Value?.ToString(), out horasReg);
                decimal.TryParse(row.Cells["Column5"].Value?.ToString(), out horasOT);
                decimal.TryParse(row.Cells["Column6"].Value?.ToString(), out horasD);

                //Calcula el total
                decimal total = (horasReg * valorRegular) + (horasOT * valorOvertime) + (horasD * valorDouble);

                row.Cells["Total"].ReadOnly = false;
                row.Cells["Total"].Value = total.ToString("0.00");
                row.Cells["Total"].ReadOnly = true;
            }
        }

        private void dgvInformacion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cargarHorasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!excelCargado)
            {
                MessageBox.Show("Primero debe cargar un archivo Excel antes de ingresar el valor de las horas", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var frmHoras = new Horas("");
            frmHoras.ShowDialog();
            ActualizarTotales();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}