using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Becas_3196323
{
    public partial class FrmRegistroAspirante : Form
    {
        private decimal _promedio;
        private decimal _ingreso;

        public FrmRegistroAspirante()
        {
            InitializeComponent();
        }

        private void FrmRegistroAspirante_Load(object sender, EventArgs e)
        {
            lblUsuario.Text = "Usuario: " + Environment.UserDomainName + "\\" + Environment.UserName;
            CargarTiposBeca();
        }

        private void CargarTiposBeca()
        {
            try
            {
                cmbTipoBeca.DataSource = DbHelper.ObtenerTiposActivos();
                cmbTipoBeca.DisplayMember = "Display";
                cmbTipoBeca.ValueMember = "IdTipo";
                cmbTipoBeca.SelectedIndex = -1;

                var info = new SqlConnectionStringBuilder(DbHelper.ConnectionString);
                lblConexion.Text = "Conectado a: " + info.InitialCatalog + " · " + info.DataSource;
            }
            catch (Exception ex)
            {
                cmbTipoBeca.DataSource = null;
                lblConexion.Text = "Sin conexión";
                MessageBox.Show(
                    "No se pudo conectar con la base de datos para cargar los tipos de beca.\n\nDetalle: " + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario()) return;

            var aspirante = new Aspirante
            {
                Dui = txtDui.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                FechaNacimiento = dtpNacimiento.Value.Date,
                Sexo = rbFemenino.Checked ? "F" : "M",
                Telefono = txtTelefono.Text.Trim(),
                Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                Institucion = txtInstitucion.Text.Trim(),
                Promedio = _promedio,
                IngresoFamiliar = _ingreso,
                IdTipo = (int)cmbTipoBeca.SelectedValue
            };

            try
            {
                int id = DbHelper.InsertarAspirante(aspirante);
                MessageBox.Show(
                    "Aspirante registrado correctamente.\nID asignado: " + id,
                    "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Ya existe un aspirante con ese DUI.",
                    "DUI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDui.Focus();
                txtDui.SelectAll();
            }
            catch (Exception ex)
            {
                lblConexion.Text = "Sin conexión";
                MessageBox.Show(
                    "Ocurrió un error al guardar el registro.\n\nDetalle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            var faltantes = new List<string>();
            if (txtDui.Text.Trim().Length == 0) faltantes.Add("DUI");
            if (txtNombres.Text.Trim().Length == 0) faltantes.Add("Nombres");
            if (txtApellidos.Text.Trim().Length == 0) faltantes.Add("Apellidos");
            if (!rbFemenino.Checked && !rbMasculino.Checked) faltantes.Add("Sexo");
            if (!txtTelefono.MaskCompleted) faltantes.Add("Teléfono");
            if (txtInstitucion.Text.Trim().Length == 0) faltantes.Add("Institución");
            if (txtPromedio.Text.Trim().Length == 0) faltantes.Add("Promedio");
            if (txtIngreso.Text.Trim().Length == 0) faltantes.Add("Ingreso familiar");
            if (cmbTipoBeca.SelectedIndex < 0) faltantes.Add("Tipo de beca");

            if (faltantes.Count > 0)
            {
                MessageBox.Show(
                    "Complete los siguientes campos obligatorios:\n\n- " + string.Join("\n- ", faltantes),
                    "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!DuiEsValido(txtDui.Text.Trim()))
                return Rechazar(txtDui, "El DUI no es válido. Verifique el formato (00000000-0) y el dígito verificador.");

            if (!SoloLetras(txtNombres.Text.Trim()))
                return Rechazar(txtNombres, "Los nombres solo pueden contener letras y espacios.");

            if (!SoloLetras(txtApellidos.Text.Trim()))
                return Rechazar(txtApellidos, "Los apellidos solo pueden contener letras y espacios.");

            int edad = CalcularEdad(dtpNacimiento.Value.Date);
            if (edad < 15 || edad > 30)
                return Rechazar(dtpNacimiento, "La edad del aspirante debe estar entre 15 y 30 años. Edad calculada: " + edad + ".");

            if (!Regex.IsMatch(txtTelefono.Text.Trim(), @"^[67]\d{3}-\d{4}$"))
                return Rechazar(txtTelefono, "El teléfono debe iniciar con 6 o 7 y tener el formato 0000-0000.");

            string correo = txtCorreo.Text.Trim();
            if (correo.Length > 0 && !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return Rechazar(txtCorreo, "El correo electrónico no tiene un formato válido.");

            string institucion = txtInstitucion.Text.Trim();
            if (institucion.Length < 5 || institucion.Length > 100)
                return Rechazar(txtInstitucion, "La institución debe tener entre 5 y 100 caracteres.");

            if (!TryParseDecimalSV(txtPromedio.Text, out _promedio) || _promedio < 6.00m || _promedio > 10.00m)
                return Rechazar(txtPromedio, "El promedio debe ser un número entre 6.00 y 10.00.");

            if (!TryParseDecimalSV(txtIngreso.Text, out _ingreso) || _ingreso < 0m || _ingreso > 9999.99m)
                return Rechazar(txtIngreso, "El ingreso familiar debe ser un número entre 0.00 y 9999.99.");

            return true;
        }

        private bool Rechazar(Control control, string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            if (control is TextBox tb) tb.SelectAll();
            return false;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtDui.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            dtpNacimiento.Value = DateTime.Today;
            rbFemenino.Checked = false;
            rbMasculino.Checked = false;
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtInstitucion.Clear();
            txtPromedio.Clear();
            txtIngreso.Clear();
            if (cmbTipoBeca.Items.Count > 0) cmbTipoBeca.SelectedIndex = -1;
            txtDui.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var respuesta = MessageBox.Show(
                "¿Desea cerrar el formulario de registro?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta == DialogResult.Yes) Close();
        }

        private void tsbRefrescar_Click(object sender, EventArgs e)
        {
            CargarTiposBeca();
        }

        private void tsbNoDisponible_Click(object sender, EventArgs e)
        {
      
        }

        private void mnuAcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "SisBecas — Registro de Aspirantes\nBeca Municipal \"Joven Lourdes\" — Alcaldía de Colón\n\nEstudiante: 3196323\nWinForms · C# · SQL Server",
                "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static bool DuiEsValido(string dui)
        {
            if (!Regex.IsMatch(dui, @"^\d{8}-\d$")) return false;
            int suma = 0;
            for (int i = 0; i < 8; i++)
                suma += (dui[i] - '0') * (9 - i);
            int resto = suma % 10;
            int digito = resto == 0 ? 0 : 10 - resto;
            return digito == (dui[9] - '0');
        }

        private static bool SoloLetras(string texto)
        {
            return Regex.IsMatch(texto, @"^[A-Za-zÁÉÍÓÚáéíóúÑñÜü ]+$");
        }

        private static int CalcularEdad(DateTime nacimiento)
        {
            DateTime hoy = DateTime.Today;
            int edad = hoy.Year - nacimiento.Year;
            if (nacimiento.Date > hoy.AddYears(-edad)) edad--;
            return edad;
        }

        private static bool TryParseDecimalSV(string texto, out decimal valor)
        {
            texto = (texto ?? string.Empty).Trim().Replace(',', '.');
            return decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

    }
}
