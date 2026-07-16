namespace Becas_3196323
{
    partial class FrmRegistroAspirante
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuArchivo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNuevo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGuardar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSepArchivo = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEdicion = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLimpiar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRegistros = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGuardarReg = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSinReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAyuda = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAcercaDe = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbNuevo = new System.Windows.Forms.ToolStripButton();
            this.tsbGuardar = new System.Windows.Forms.ToolStripButton();
            this.tsbSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbBuscar = new System.Windows.Forms.ToolStripButton();
            this.tsbImprimir = new System.Windows.Forms.ToolStripButton();
            this.tsbSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRefrescar = new System.Windows.Forms.ToolStripButton();
            this.tsbSalir = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblConexion = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblSpring = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblUsuario = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpPersonales = new System.Windows.Forms.GroupBox();
            this.grpSexo = new System.Windows.Forms.GroupBox();
            this.rbFemenino = new System.Windows.Forms.RadioButton();
            this.rbMasculino = new System.Windows.Forms.RadioButton();
            this.dtpNacimiento = new System.Windows.Forms.DateTimePicker();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.txtDui = new System.Windows.Forms.TextBox();
            this.lblNacimiento = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblNombres = new System.Windows.Forms.Label();
            this.lblDui = new System.Windows.Forms.Label();
            this.grpContacto = new System.Windows.Forms.GroupBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.MaskedTextBox();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.grpAcademicos = new System.Windows.Forms.GroupBox();
            this.cmbTipoBeca = new System.Windows.Forms.ComboBox();
            this.txtIngreso = new System.Windows.Forms.TextBox();
            this.txtPromedio = new System.Windows.Forms.TextBox();
            this.txtInstitucion = new System.Windows.Forms.TextBox();
            this.lblTipoBeca = new System.Windows.Forms.Label();
            this.lblIngreso = new System.Windows.Forms.Label();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.lblInstitucion = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.grpPersonales.SuspendLayout();
            this.grpSexo.SuspendLayout();
            this.grpContacto.SuspendLayout();
            this.grpAcademicos.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuArchivo,
            this.menuEdicion,
            this.menuRegistros,
            this.menuReportes,
            this.menuAyuda});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(779, 28);
            this.menuStrip1.TabIndex = 0;
            // 
            // menuArchivo
            // 
            this.menuArchivo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNuevo,
            this.mnuGuardar,
            this.mnuSepArchivo,
            this.mnuSalir});
            this.menuArchivo.Name = "menuArchivo";
            this.menuArchivo.Size = new System.Drawing.Size(73, 24);
            this.menuArchivo.Text = "&Archivo";
            // 
            // mnuNuevo
            // 
            this.mnuNuevo.Name = "mnuNuevo";
            this.mnuNuevo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuNuevo.Size = new System.Drawing.Size(195, 26);
            this.mnuNuevo.Text = "&Nuevo";
            this.mnuNuevo.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // mnuGuardar
            // 
            this.mnuGuardar.Name = "mnuGuardar";
            this.mnuGuardar.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuGuardar.Size = new System.Drawing.Size(195, 26);
            this.mnuGuardar.Text = "&Guardar";
            this.mnuGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // mnuSepArchivo
            // 
            this.mnuSepArchivo.Name = "mnuSepArchivo";
            this.mnuSepArchivo.Size = new System.Drawing.Size(192, 6);
            // 
            // mnuSalir
            // 
            this.mnuSalir.Name = "mnuSalir";
            this.mnuSalir.Size = new System.Drawing.Size(195, 26);
            this.mnuSalir.Text = "&Salir";
            this.mnuSalir.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // menuEdicion
            // 
            this.menuEdicion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLimpiar});
            this.menuEdicion.Name = "menuEdicion";
            this.menuEdicion.Size = new System.Drawing.Size(72, 24);
            this.menuEdicion.Text = "&Edición";
            // 
            // mnuLimpiar
            // 
            this.mnuLimpiar.Name = "mnuLimpiar";
            this.mnuLimpiar.Size = new System.Drawing.Size(198, 26);
            this.mnuLimpiar.Text = "&Limpiar campos";
            this.mnuLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // menuRegistros
            // 
            this.menuRegistros.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGuardarReg});
            this.menuRegistros.Name = "menuRegistros";
            this.menuRegistros.Size = new System.Drawing.Size(84, 24);
            this.menuRegistros.Text = "&Registros";
            // 
            // mnuGuardarReg
            // 
            this.mnuGuardarReg.Name = "mnuGuardarReg";
            this.mnuGuardarReg.Size = new System.Drawing.Size(210, 26);
            this.mnuGuardarReg.Text = "&Guardar aspirante";
            this.mnuGuardarReg.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // menuReportes
            // 
            this.menuReportes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSinReportes});
            this.menuReportes.Name = "menuReportes";
            this.menuReportes.Size = new System.Drawing.Size(82, 24);
            this.menuReportes.Text = "R&eportes";
            // 
            // mnuSinReportes
            // 
            this.mnuSinReportes.Enabled = false;
            this.mnuSinReportes.Name = "mnuSinReportes";
            this.mnuSinReportes.Size = new System.Drawing.Size(281, 26);
            this.mnuSinReportes.Text = "(sin reportes en esta versión)";
            // 
            // menuAyuda
            // 
            this.menuAyuda.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAcercaDe});
            this.menuAyuda.Name = "menuAyuda";
            this.menuAyuda.Size = new System.Drawing.Size(65, 24);
            this.menuAyuda.Text = "Ay&uda";
            // 
            // mnuAcercaDe
            // 
            this.mnuAcercaDe.Name = "mnuAcercaDe";
            this.mnuAcercaDe.Size = new System.Drawing.Size(167, 26);
            this.mnuAcercaDe.Text = "&Acerca de...";
            this.mnuAcercaDe.Click += new System.EventHandler(this.mnuAcercaDe_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNuevo,
            this.tsbGuardar,
            this.tsbSep1,
            this.tsbBuscar,
            this.tsbImprimir,
            this.tsbSep2,
            this.tsbRefrescar,
            this.tsbSalir});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(779, 27);
            this.toolStrip1.TabIndex = 1;
            // 
            // tsbNuevo
            // 
            this.tsbNuevo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbNuevo.Image = global::Becas_3196323.Properties.Resources.iconoNuevo;
            this.tsbNuevo.Name = "tsbNuevo";
            this.tsbNuevo.Size = new System.Drawing.Size(29, 24);
            this.tsbNuevo.Text = "Nuevo";
            this.tsbNuevo.ToolTipText = "Nuevo (limpiar campos)";
            this.tsbNuevo.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tsbGuardar
            // 
            this.tsbGuardar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbGuardar.Image = global::Becas_3196323.Properties.Resources.iconoGuardar;
            this.tsbGuardar.Name = "tsbGuardar";
            this.tsbGuardar.Size = new System.Drawing.Size(29, 24);
            this.tsbGuardar.Text = "Guardar";
            this.tsbGuardar.ToolTipText = "Guardar aspirante";
            this.tsbGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // tsbSep1
            // 
            this.tsbSep1.Name = "tsbSep1";
            this.tsbSep1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbBuscar
            // 
            this.tsbBuscar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbBuscar.Image = global::Becas_3196323.Properties.Resources.iconoBuscar;
            this.tsbBuscar.Name = "tsbBuscar";
            this.tsbBuscar.Size = new System.Drawing.Size(29, 24);
            this.tsbBuscar.Text = "Buscar";
            this.tsbBuscar.ToolTipText = "Buscar";
            this.tsbBuscar.Click += new System.EventHandler(this.tsbNoDisponible_Click);
            // 
            // tsbImprimir
            // 
            this.tsbImprimir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbImprimir.Image = global::Becas_3196323.Properties.Resources.iconoImprimir;
            this.tsbImprimir.Name = "tsbImprimir";
            this.tsbImprimir.Size = new System.Drawing.Size(29, 24);
            this.tsbImprimir.Text = "Imprimir";
            this.tsbImprimir.ToolTipText = "Imprimir";
            this.tsbImprimir.Click += new System.EventHandler(this.tsbNoDisponible_Click);
            // 
            // tsbSep2
            // 
            this.tsbSep2.Name = "tsbSep2";
            this.tsbSep2.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbRefrescar
            // 
            this.tsbRefrescar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbRefrescar.Image = global::Becas_3196323.Properties.Resources.iconoRefrescar;
            this.tsbRefrescar.Name = "tsbRefrescar";
            this.tsbRefrescar.Size = new System.Drawing.Size(29, 24);
            this.tsbRefrescar.Text = "Refrescar";
            this.tsbRefrescar.ToolTipText = "Refrescar tipos de beca";
            this.tsbRefrescar.Click += new System.EventHandler(this.tsbRefrescar_Click);
            // 
            // tsbSalir
            // 
            this.tsbSalir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbSalir.Image = global::Becas_3196323.Properties.Resources.iconoSalir;
            this.tsbSalir.Name = "tsbSalir";
            this.tsbSalir.Size = new System.Drawing.Size(29, 24);
            this.tsbSalir.Text = "Salir";
            this.tsbSalir.ToolTipText = "Salir";
            this.tsbSalir.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblConexion,
            this.lblSpring,
            this.lblUsuario});
            this.statusStrip1.Location = new System.Drawing.Point(0, 737);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(779, 26);
            this.statusStrip1.TabIndex = 2;
            // 
            // lblConexion
            // 
            this.lblConexion.Name = "lblConexion";
            this.lblConexion.Size = new System.Drawing.Size(93, 20);
            this.lblConexion.Text = "Sin conexión";
            // 
            // lblSpring
            // 
            this.lblSpring.Name = "lblSpring";
            this.lblSpring.Size = new System.Drawing.Size(585, 20);
            this.lblSpring.Spring = true;
            // 
            // lblUsuario
            // 
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(81, 20);
            this.lblUsuario.Text = "Usuario: —";
            // 
            // grpPersonales
            // 
            this.grpPersonales.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPersonales.Controls.Add(this.grpSexo);
            this.grpPersonales.Controls.Add(this.dtpNacimiento);
            this.grpPersonales.Controls.Add(this.txtApellidos);
            this.grpPersonales.Controls.Add(this.txtNombres);
            this.grpPersonales.Controls.Add(this.txtDui);
            this.grpPersonales.Controls.Add(this.lblNacimiento);
            this.grpPersonales.Controls.Add(this.lblApellidos);
            this.grpPersonales.Controls.Add(this.lblNombres);
            this.grpPersonales.Controls.Add(this.lblDui);
            this.grpPersonales.Location = new System.Drawing.Point(16, 71);
            this.grpPersonales.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPersonales.Name = "grpPersonales";
            this.grpPersonales.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPersonales.Size = new System.Drawing.Size(747, 265);
            this.grpPersonales.TabIndex = 3;
            this.grpPersonales.TabStop = false;
            this.grpPersonales.Text = "Datos personales";
            // 
            // grpSexo
            // 
            this.grpSexo.Controls.Add(this.rbFemenino);
            this.grpSexo.Controls.Add(this.rbMasculino);
            this.grpSexo.Location = new System.Drawing.Point(240, 185);
            this.grpSexo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpSexo.Name = "grpSexo";
            this.grpSexo.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpSexo.Size = new System.Drawing.Size(400, 68);
            this.grpSexo.TabIndex = 8;
            this.grpSexo.TabStop = false;
            this.grpSexo.Text = "Sexo *";
            // 
            // rbFemenino
            // 
            this.rbFemenino.AutoSize = true;
            this.rbFemenino.Location = new System.Drawing.Point(27, 27);
            this.rbFemenino.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbFemenino.Name = "rbFemenino";
            this.rbFemenino.Size = new System.Drawing.Size(88, 20);
            this.rbFemenino.TabIndex = 0;
            this.rbFemenino.Text = "Femenino";
            this.rbFemenino.UseVisualStyleBackColor = true;
            // 
            // rbMasculino
            // 
            this.rbMasculino.AutoSize = true;
            this.rbMasculino.Location = new System.Drawing.Point(200, 27);
            this.rbMasculino.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbMasculino.Name = "rbMasculino";
            this.rbMasculino.Size = new System.Drawing.Size(89, 20);
            this.rbMasculino.TabIndex = 1;
            this.rbMasculino.Text = "Masculino";
            this.rbMasculino.UseVisualStyleBackColor = true;
            // 
            // dtpNacimiento
            // 
            this.dtpNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNacimiento.Location = new System.Drawing.Point(240, 144);
            this.dtpNacimiento.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpNacimiento.Name = "dtpNacimiento";
            this.dtpNacimiento.Size = new System.Drawing.Size(185, 22);
            this.dtpNacimiento.TabIndex = 7;
            // 
            // txtApellidos
            // 
            this.txtApellidos.Location = new System.Drawing.Point(240, 107);
            this.txtApellidos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtApellidos.MaxLength = 60;
            this.txtApellidos.Name = "txtApellidos";
            this.txtApellidos.Size = new System.Drawing.Size(479, 22);
            this.txtApellidos.TabIndex = 5;
            // 
            // txtNombres
            // 
            this.txtNombres.Location = new System.Drawing.Point(240, 70);
            this.txtNombres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNombres.MaxLength = 60;
            this.txtNombres.Name = "txtNombres";
            this.txtNombres.Size = new System.Drawing.Size(479, 22);
            this.txtNombres.TabIndex = 3;
            // 
            // txtDui
            // 
            this.txtDui.Location = new System.Drawing.Point(240, 33);
            this.txtDui.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDui.MaxLength = 10;
            this.txtDui.Name = "txtDui";
            this.txtDui.Size = new System.Drawing.Size(199, 22);
            this.txtDui.TabIndex = 1;
            // 
            // lblNacimiento
            // 
            this.lblNacimiento.AutoSize = true;
            this.lblNacimiento.Location = new System.Drawing.Point(23, 148);
            this.lblNacimiento.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNacimiento.Name = "lblNacimiento";
            this.lblNacimiento.Size = new System.Drawing.Size(143, 16);
            this.lblNacimiento.TabIndex = 6;
            this.lblNacimiento.Text = "Fecha de nacimiento: *";
            // 
            // lblApellidos
            // 
            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location = new System.Drawing.Point(23, 111);
            this.lblApellidos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblApellidos.Name = "lblApellidos";
            this.lblApellidos.Size = new System.Drawing.Size(75, 16);
            this.lblApellidos.TabIndex = 4;
            this.lblApellidos.Text = "Apellidos: *";
            // 
            // lblNombres
            // 
            this.lblNombres.AutoSize = true;
            this.lblNombres.Location = new System.Drawing.Point(23, 74);
            this.lblNombres.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNombres.Name = "lblNombres";
            this.lblNombres.Size = new System.Drawing.Size(74, 16);
            this.lblNombres.TabIndex = 2;
            this.lblNombres.Text = "Nombres: *";
            // 
            // lblDui
            // 
            this.lblDui.AutoSize = true;
            this.lblDui.Location = new System.Drawing.Point(23, 37);
            this.lblDui.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDui.Name = "lblDui";
            this.lblDui.Size = new System.Drawing.Size(119, 16);
            this.lblDui.TabIndex = 0;
            this.lblDui.Text = "DUI (00000000-0): *";
            // 
            // grpContacto
            // 
            this.grpContacto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpContacto.Controls.Add(this.txtCorreo);
            this.grpContacto.Controls.Add(this.txtTelefono);
            this.grpContacto.Controls.Add(this.lblCorreo);
            this.grpContacto.Controls.Add(this.lblTelefono);
            this.grpContacto.Location = new System.Drawing.Point(16, 351);
            this.grpContacto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpContacto.Name = "grpContacto";
            this.grpContacto.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpContacto.Size = new System.Drawing.Size(747, 117);
            this.grpContacto.TabIndex = 4;
            this.grpContacto.TabStop = false;
            this.grpContacto.Text = "Contacto";
            // 
            // txtCorreo
            // 
            this.txtCorreo.Location = new System.Drawing.Point(240, 70);
            this.txtCorreo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCorreo.MaxLength = 80;
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(479, 22);
            this.txtCorreo.TabIndex = 3;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(240, 33);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTelefono.Mask = "0000-0000";
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(185, 22);
            this.txtTelefono.TabIndex = 1;
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Location = new System.Drawing.Point(23, 74);
            this.lblCorreo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(120, 16);
            this.lblCorreo.TabIndex = 2;
            this.lblCorreo.Text = "Correo electrónico:";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(23, 37);
            this.lblTelefono.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(72, 16);
            this.lblTelefono.TabIndex = 0;
            this.lblTelefono.Text = "Teléfono: *";
            // 
            // grpAcademicos
            // 
            this.grpAcademicos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpAcademicos.Controls.Add(this.cmbTipoBeca);
            this.grpAcademicos.Controls.Add(this.txtIngreso);
            this.grpAcademicos.Controls.Add(this.txtPromedio);
            this.grpAcademicos.Controls.Add(this.txtInstitucion);
            this.grpAcademicos.Controls.Add(this.lblTipoBeca);
            this.grpAcademicos.Controls.Add(this.lblIngreso);
            this.grpAcademicos.Controls.Add(this.lblPromedio);
            this.grpAcademicos.Controls.Add(this.lblInstitucion);
            this.grpAcademicos.Location = new System.Drawing.Point(16, 482);
            this.grpAcademicos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAcademicos.Name = "grpAcademicos";
            this.grpAcademicos.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpAcademicos.Size = new System.Drawing.Size(747, 197);
            this.grpAcademicos.TabIndex = 5;
            this.grpAcademicos.TabStop = false;
            this.grpAcademicos.Text = "Datos académicos y económicos";
            // 
            // cmbTipoBeca
            // 
            this.cmbTipoBeca.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoBeca.FormattingEnabled = true;
            this.cmbTipoBeca.Location = new System.Drawing.Point(240, 144);
            this.cmbTipoBeca.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbTipoBeca.Name = "cmbTipoBeca";
            this.cmbTipoBeca.Size = new System.Drawing.Size(479, 24);
            this.cmbTipoBeca.TabIndex = 7;
            // 
            // txtIngreso
            // 
            this.txtIngreso.Location = new System.Drawing.Point(240, 107);
            this.txtIngreso.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtIngreso.MaxLength = 10;
            this.txtIngreso.Name = "txtIngreso";
            this.txtIngreso.Size = new System.Drawing.Size(159, 22);
            this.txtIngreso.TabIndex = 5;
            // 
            // txtPromedio
            // 
            this.txtPromedio.Location = new System.Drawing.Point(240, 70);
            this.txtPromedio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPromedio.MaxLength = 5;
            this.txtPromedio.Name = "txtPromedio";
            this.txtPromedio.Size = new System.Drawing.Size(119, 22);
            this.txtPromedio.TabIndex = 3;
            // 
            // txtInstitucion
            // 
            this.txtInstitucion.Location = new System.Drawing.Point(240, 33);
            this.txtInstitucion.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtInstitucion.MaxLength = 100;
            this.txtInstitucion.Name = "txtInstitucion";
            this.txtInstitucion.Size = new System.Drawing.Size(479, 22);
            this.txtInstitucion.TabIndex = 1;
            // 
            // lblTipoBeca
            // 
            this.lblTipoBeca.AutoSize = true;
            this.lblTipoBeca.Location = new System.Drawing.Point(23, 148);
            this.lblTipoBeca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTipoBeca.Name = "lblTipoBeca";
            this.lblTipoBeca.Size = new System.Drawing.Size(99, 16);
            this.lblTipoBeca.TabIndex = 6;
            this.lblTipoBeca.Text = "Tipo de beca: *";
            // 
            // lblIngreso
            // 
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Location = new System.Drawing.Point(23, 111);
            this.lblIngreso.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(149, 16);
            this.lblIngreso.TabIndex = 4;
            this.lblIngreso.Text = "Ingreso familiar (USD): *";
            // 
            // lblPromedio
            // 
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Location = new System.Drawing.Point(23, 74);
            this.lblPromedio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(147, 16);
            this.lblPromedio.TabIndex = 2;
            this.lblPromedio.Text = "Promedio (6.00-10.00): *";
            // 
            // lblInstitucion
            // 
            this.lblInstitucion.AutoSize = true;
            this.lblInstitucion.Location = new System.Drawing.Point(23, 37);
            this.lblInstitucion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInstitucion.Name = "lblInstitucion";
            this.lblInstitucion.Size = new System.Drawing.Size(76, 16);
            this.lblInstitucion.TabIndex = 0;
            this.lblInstitucion.Text = "Institución: *";
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(93)))), ((int)(((byte)(171)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(643, 692);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 34);
            this.btnGuardar.TabIndex = 8;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimpiar.Location = new System.Drawing.Point(403, 692);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(112, 34);
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.Location = new System.Drawing.Point(523, 692);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(112, 34);
            this.btnCancelar.TabIndex = 7;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // FrmRegistroAspirante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(779, 763);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.grpAcademicos);
            this.Controls.Add(this.grpContacto);
            this.Controls.Add(this.grpPersonales);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(794, 800);
            this.Name = "FrmRegistroAspirante";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.FrmRegistroAspirante_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.grpPersonales.ResumeLayout(false);
            this.grpPersonales.PerformLayout();
            this.grpSexo.ResumeLayout(false);
            this.grpSexo.PerformLayout();
            this.grpContacto.ResumeLayout(false);
            this.grpContacto.PerformLayout();
            this.grpAcademicos.ResumeLayout(false);
            this.grpAcademicos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuArchivo;
        private System.Windows.Forms.ToolStripMenuItem mnuNuevo;
        private System.Windows.Forms.ToolStripMenuItem mnuGuardar;
        private System.Windows.Forms.ToolStripSeparator mnuSepArchivo;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.ToolStripMenuItem menuEdicion;
        private System.Windows.Forms.ToolStripMenuItem mnuLimpiar;
        private System.Windows.Forms.ToolStripMenuItem menuRegistros;
        private System.Windows.Forms.ToolStripMenuItem mnuGuardarReg;
        private System.Windows.Forms.ToolStripMenuItem menuReportes;
        private System.Windows.Forms.ToolStripMenuItem mnuSinReportes;
        private System.Windows.Forms.ToolStripMenuItem menuAyuda;
        private System.Windows.Forms.ToolStripMenuItem mnuAcercaDe;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbNuevo;
        private System.Windows.Forms.ToolStripButton tsbGuardar;
        private System.Windows.Forms.ToolStripSeparator tsbSep1;
        private System.Windows.Forms.ToolStripButton tsbBuscar;
        private System.Windows.Forms.ToolStripButton tsbImprimir;
        private System.Windows.Forms.ToolStripSeparator tsbSep2;
        private System.Windows.Forms.ToolStripButton tsbRefrescar;
        private System.Windows.Forms.ToolStripButton tsbSalir;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblConexion;
        private System.Windows.Forms.ToolStripStatusLabel lblSpring;
        private System.Windows.Forms.ToolStripStatusLabel lblUsuario;
        private System.Windows.Forms.GroupBox grpPersonales;
        private System.Windows.Forms.GroupBox grpSexo;
        private System.Windows.Forms.RadioButton rbFemenino;
        private System.Windows.Forms.RadioButton rbMasculino;
        private System.Windows.Forms.DateTimePicker dtpNacimiento;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.TextBox txtDui;
        private System.Windows.Forms.Label lblNacimiento;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblDui;
        private System.Windows.Forms.GroupBox grpContacto;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.MaskedTextBox txtTelefono;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.GroupBox grpAcademicos;
        private System.Windows.Forms.ComboBox cmbTipoBeca;
        private System.Windows.Forms.TextBox txtIngreso;
        private System.Windows.Forms.TextBox txtPromedio;
        private System.Windows.Forms.TextBox txtInstitucion;
        private System.Windows.Forms.Label lblTipoBeca;
        private System.Windows.Forms.Label lblIngreso;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label lblInstitucion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
