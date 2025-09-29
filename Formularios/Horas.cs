using NominaPractica2.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace NominaPractica2.Formularios
{
    public partial class Horas : Form
    {
        public string Empleado { get; set; }
        public Action<decimal, decimal, decimal> OnValoresChanged;//Notifica los valores ingresados

        public Horas(string ee)
        {
            InitializeComponent();
            Empleado = ee;

            txtRegular.TextChanged += GuardarYActualizar;
            txtOvertime.TextChanged += GuardarYActualizar;
            txtDouble.TextChanged += GuardarYActualizar;

            CargarValoresHoras();
        }

        private void GuardarYActualizar(object sender, EventArgs e)
        {
            //Convierte el texto de los campos a decimal, si no se puede se coloca 0
            decimal valReg = decimal.TryParse(txtRegular.Text, out valReg) ? valReg : 0;
            decimal valOt = decimal.TryParse(txtOvertime.Text, out valOt) ? valOt : 0;
            decimal valDbl = decimal.TryParse(txtDouble.Text, out valDbl) ? valDbl : 0;

            //Crea un objeto con los valores ingresados para serializarlo
            var valores = new HorasEmpleado
            {
                ValorRegular = valReg,
                ValorOvertime = valOt,
                ValorDouble = valDbl
            };

            //Guarda los valores en un archivo JSON
            File.WriteAllText("valores_horas.json", JsonConvert.SerializeObject(valores));

            
            OnValoresChanged?.Invoke(valReg, valOt, valDbl);
        }

        private void CargarValoresHoras()
        {
            //Construye la ruta del archivo JSON usando el nombre del empleado
            string path = $"{Empleado}_horas.json";
            if (File.Exists(path))
            {
                //Lee y deserializa el archivo JSON para cargar los valores en los campos
                var json = File.ReadAllText(path);
                var valores = JsonConvert.DeserializeObject<HorasEmpleado>(json);
                txtRegular.Text = valores?.ValorRegular.ToString() ?? "0";
                txtOvertime.Text = valores?.ValorOvertime.ToString() ?? "0";
                txtDouble.Text = valores?.ValorDouble.ToString() ?? "0";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}

