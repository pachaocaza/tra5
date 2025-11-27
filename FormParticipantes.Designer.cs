
namespace tra5
{
    partial class FormParticipantes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormParticipantes));
            this.btnEditar = new System.Windows.Forms.Button();
            this.dataParticipantes = new System.Windows.Forms.DataGridView();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEquipo = new System.Windows.Forms.TextBox();
            this.lblEquipo = new System.Windows.Forms.Label();
            this.lblDNI = new System.Windows.Forms.Label();
            this.lblNombreCiclista = new System.Windows.Forms.Label();
            this.lblEdad = new System.Windows.Forms.Label();
            this.btnCargar = new System.Windows.Forms.Button();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cxbCategoria = new System.Windows.Forms.ComboBox();
            this.lblCarrera = new System.Windows.Forms.Label();
            this.cxbCarrera = new System.Windows.Forms.ComboBox();
            this.mkbxDNI = new System.Windows.Forms.MaskedTextBox();
            this.mtbxTiempo = new System.Windows.Forms.MaskedTextBox();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.opcionesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mkbxEdad = new System.Windows.Forms.MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataParticipantes)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(923, 91);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(75, 23);
            this.btnEditar.TabIndex = 11;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.BtnEditar_Click_1);
            // 
            // dataParticipantes
            // 
            this.dataParticipantes.AllowUserToAddRows = false;
            this.dataParticipantes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataParticipantes.Location = new System.Drawing.Point(56, 213);
            this.dataParticipantes.Name = "dataParticipantes";
            this.dataParticipantes.Size = new System.Drawing.Size(942, 168);
            this.dataParticipantes.TabIndex = 13;
            this.dataParticipantes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataParticipantes_CellClick);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(923, 58);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 10;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.BtnEliminar_Click);
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(161, 26);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 30;
            // 
            // txtEquipo
            // 
            this.txtEquipo.Location = new System.Drawing.Point(161, 104);
            this.txtEquipo.Name = "txtEquipo";
            this.txtEquipo.Size = new System.Drawing.Size(100, 20);
            this.txtEquipo.TabIndex = 28;
            // 
            // lblEquipo
            // 
            this.lblEquipo.AutoSize = true;
            this.lblEquipo.Location = new System.Drawing.Point(53, 107);
            this.lblEquipo.Name = "lblEquipo";
            this.lblEquipo.Size = new System.Drawing.Size(40, 13);
            this.lblEquipo.TabIndex = 25;
            this.lblEquipo.Text = "Equipo";
            // 
            // lblDNI
            // 
            this.lblDNI.AutoSize = true;
            this.lblDNI.Location = new System.Drawing.Point(53, 55);
            this.lblDNI.Name = "lblDNI";
            this.lblDNI.Size = new System.Drawing.Size(26, 13);
            this.lblDNI.TabIndex = 24;
            this.lblDNI.Text = "DNI";
            // 
            // lblNombreCiclista
            // 
            this.lblNombreCiclista.AutoSize = true;
            this.lblNombreCiclista.Location = new System.Drawing.Point(53, 29);
            this.lblNombreCiclista.Name = "lblNombreCiclista";
            this.lblNombreCiclista.Size = new System.Drawing.Size(97, 13);
            this.lblNombreCiclista.TabIndex = 23;
            this.lblNombreCiclista.Text = "Nombre del Ciclista";
            // 
            // lblEdad
            // 
            this.lblEdad.AutoSize = true;
            this.lblEdad.Location = new System.Drawing.Point(53, 81);
            this.lblEdad.Name = "lblEdad";
            this.lblEdad.Size = new System.Drawing.Size(32, 13);
            this.lblEdad.TabIndex = 21;
            this.lblEdad.Text = "Edad";
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(923, 29);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(75, 23);
            this.btnCargar.TabIndex = 18;
            this.btnCargar.Text = "Cargar";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.BtnCargar_Click);
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Location = new System.Drawing.Point(470, 33);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(52, 13);
            this.lblCategoria.TabIndex = 34;
            this.lblCategoria.Text = "Categoria";
            // 
            // cxbCategoria
            // 
            this.cxbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cxbCategoria.FormattingEnabled = true;
            this.cxbCategoria.Items.AddRange(new object[] {
            "XC (Cross Country)",
            "Trail",
            "All Mountain",
            "Enduro",
            "DH (Downhill)"});
            this.cxbCategoria.Location = new System.Drawing.Point(541, 29);
            this.cxbCategoria.Name = "cxbCategoria";
            this.cxbCategoria.Size = new System.Drawing.Size(121, 21);
            this.cxbCategoria.TabIndex = 36;
            // 
            // lblCarrera
            // 
            this.lblCarrera.AutoSize = true;
            this.lblCarrera.Location = new System.Drawing.Point(470, 67);
            this.lblCarrera.Name = "lblCarrera";
            this.lblCarrera.Size = new System.Drawing.Size(41, 13);
            this.lblCarrera.TabIndex = 37;
            this.lblCarrera.Text = "Carrera";
            // 
            // cxbCarrera
            // 
            this.cxbCarrera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cxbCarrera.FormattingEnabled = true;
            this.cxbCarrera.Items.AddRange(new object[] {
            ""});
            this.cxbCarrera.Location = new System.Drawing.Point(541, 67);
            this.cxbCarrera.Name = "cxbCarrera";
            this.cxbCarrera.Size = new System.Drawing.Size(121, 21);
            this.cxbCarrera.TabIndex = 7;
            // 
            // mkbxDNI
            // 
            this.mkbxDNI.Location = new System.Drawing.Point(161, 52);
            this.mkbxDNI.Mask = "00.000.000";
            this.mkbxDNI.Name = "mkbxDNI";
            this.mkbxDNI.Size = new System.Drawing.Size(100, 20);
            this.mkbxDNI.TabIndex = 40;
            // 
            // mtbxTiempo
            // 
            this.mtbxTiempo.Location = new System.Drawing.Point(541, 98);
            this.mtbxTiempo.Mask = "00:00:00";
            this.mtbxTiempo.Name = "mtbxTiempo";
            this.mtbxTiempo.Size = new System.Drawing.Size(100, 20);
            this.mtbxTiempo.TabIndex = 8;
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(477, 101);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(42, 13);
            this.lblTiempo.TabIndex = 42;
            this.lblTiempo.Text = "Tiempo";
            // 
            // btnAplicar
            // 
            this.btnAplicar.Location = new System.Drawing.Point(923, 28);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(75, 23);
            this.btnAplicar.TabIndex = 9;
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.UseVisualStyleBackColor = true;
            this.btnAplicar.Visible = false;
            this.btnAplicar.Click += new System.EventHandler(this.BtnAplicar_Click);
            // 
            // btnVolver
            // 
            this.btnVolver.Location = new System.Drawing.Point(923, 120);
            this.btnVolver.Name = "btnVolver";
            this.btnVolver.Size = new System.Drawing.Size(75, 23);
            this.btnVolver.TabIndex = 12;
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Visible = false;
            this.btnVolver.Click += new System.EventHandler(this.BtnVolver_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(923, 120);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 56;
            this.btnBuscar.Text = "buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.opcionesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1370, 24);
            this.menuStrip1.TabIndex = 61;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // opcionesToolStripMenuItem
            // 
            this.opcionesToolStripMenuItem.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.opcionesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.opcionesToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("opcionesToolStripMenuItem.Image")));
            this.opcionesToolStripMenuItem.Name = "opcionesToolStripMenuItem";
            this.opcionesToolStripMenuItem.Size = new System.Drawing.Size(85, 20);
            this.opcionesToolStripMenuItem.Text = "Opciones";
            this.opcionesToolStripMenuItem.Click += new System.EventHandler(this.OpcionesToolStripMenuItem_Click);
            // 
            // mkbxEdad
            // 
            this.mkbxEdad.Location = new System.Drawing.Point(161, 78);
            this.mkbxEdad.Mask = "00";
            this.mkbxEdad.Name = "mkbxEdad";
            this.mkbxEdad.Size = new System.Drawing.Size(100, 20);
            this.mkbxEdad.TabIndex = 62;
            // 
            // FormParticipantes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.mkbxEdad);
            this.Controls.Add(this.btnAplicar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.mtbxTiempo);
            this.Controls.Add(this.lblTiempo);
            this.Controls.Add(this.mkbxDNI);
            this.Controls.Add(this.cxbCarrera);
            this.Controls.Add(this.lblCarrera);
            this.Controls.Add(this.cxbCategoria);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.dataParticipantes);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtEquipo);
            this.Controls.Add(this.lblEquipo);
            this.Controls.Add(this.lblDNI);
            this.Controls.Add(this.lblNombreCiclista);
            this.Controls.Add(this.lblEdad);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.menuStrip1);
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormParticipantes";
            this.Text = "FormParticipantes";
            this.Load += new System.EventHandler(this.FormParticipantes_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormParticipantes_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataParticipantes)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.DataGridView dataParticipantes;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtEquipo;
        private System.Windows.Forms.Label lblEquipo;
        private System.Windows.Forms.Label lblDNI;
        private System.Windows.Forms.Label lblNombreCiclista;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cxbCategoria;
        private System.Windows.Forms.Label lblCarrera;
        private System.Windows.Forms.ComboBox cxbCarrera;
        private System.Windows.Forms.MaskedTextBox mkbxDNI;
        private System.Windows.Forms.MaskedTextBox mtbxTiempo;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem opcionesToolStripMenuItem;
        private System.Windows.Forms.MaskedTextBox mkbxEdad;
    }
}