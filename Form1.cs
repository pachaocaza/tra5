using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace tra5
{
    public partial class Form1 : Form
    {
        //readonly string Conexion = "Server=localhost; Database=control-carreras; Uid=root; Pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }
        private void CargarDatos()
        {
            string consulta = "SELECT idCarrera, nombre, DATE_FORMAT(fecha, '%Y-%m-%d') AS fecha, lugar, distancia, tipoCircuito, estado FROM carreras";

            MySqlDataAdapter da = new MySqlDataAdapter(consulta, Conexion.cadena);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        void Limpiar()
        {
            txtNombre.Text = "";
            txtLugar.Text = "";
            txtTipoCircuito.Text = "";
            mkbxDistancia.Text = "";

            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = " ";   
        }

        
        private void BtnCargar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtLugar.Text) ||
                string.IsNullOrWhiteSpace(mkbxDistancia.Text) ||
                string.IsNullOrWhiteSpace(txtTipoCircuito.Text) ||
                string.IsNullOrWhiteSpace(cbxEstado.Text))
            {
                MessageBox.Show("Debe completar todos los campos antes de guardar.", "Campos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "INSERT INTO carreras (nombre, fecha, lugar, distancia, tipoCircuito, estado) " +
               "VALUES (@nombre, @fecha, @lugar, @distancia, @tipoCircuito, @estado)";

            using (MySqlConnection cn = new MySqlConnection(Conexion.cadena))
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand(query, cn);

                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);

                cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value);  
                cmd.Parameters.AddWithValue("@lugar", txtLugar.Text);
                cmd.Parameters.AddWithValue("@distancia", mkbxDistancia.Text);
                cmd.Parameters.AddWithValue("@tipoCircuito", txtTipoCircuito.Text);
                cmd.Parameters.AddWithValue("@estado", cbxEstado.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Carrera agregada.");
            Limpiar();
            CargarDatos();
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataGridView1.Rows[e.RowIndex].IsNewRow)
                return;

            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

                idSeleccionado = Convert.ToInt32(fila.Cells["idCarrera"].Value);

                txtNombre.Text = fila.Cells["nombre"].Value.ToString();
                dtpFecha.Value = Convert.ToDateTime(fila.Cells["fecha"].Value);
                txtLugar.Text = fila.Cells["lugar"].Value.ToString();
                mkbxDistancia.Text = fila.Cells["distancia"].Value.ToString();
                txtTipoCircuito.Text = fila.Cells["tipoCircuito"].Value.ToString();
                cbxEstado.SelectedItem = fila.Cells["estado"].Value.ToString() == "1" ? "ACTIVO" : "INACTIVO";
            }
        }
        private int idSeleccionado = 0;

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una fila antes de modificar.");
                return;
            }

            string query = "UPDATE carreras SET nombre=@nombre, fecha=@fecha, lugar=@lugar, distancia=@distancia, tipoCircuito=@tipoCircuito, estado=@estado WHERE idCarrera=@id";

            using (MySqlConnection cn = new MySqlConnection(Conexion.cadena))
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand(query, cn);

                int estado = cbxEstado.SelectedItem.ToString() == "ACTIVO" ? 1 : 0;

                cmd.Parameters.AddWithValue("@id", idSeleccionado);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value);
                cmd.Parameters.AddWithValue("@lugar", txtLugar.Text);
                cmd.Parameters.AddWithValue("@distancia", mkbxDistancia.Text);
                cmd.Parameters.AddWithValue("@tipoCircuito", txtTipoCircuito.Text);
                cmd.Parameters.AddWithValue("@estado", estado);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Carrera modificada correctamente.");
            Limpiar();
            CargarDatos();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea eliminar este registro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmacion == DialogResult.No)
                return;

            string query = "DELETE FROM carreras WHERE idCarrera=@id";

            using (MySqlConnection cn = new MySqlConnection(Conexion.cadena))
            {
                cn.Open();
                MySqlCommand cmd = new MySqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@id", idSeleccionado);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Registro eliminado correctamente.");

            idSeleccionado = 0; 
            CargarDatos();
            Limpiar();
        }

        private void OpcionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMenu frm = new FormMenu();
            frm.Show();
            this.Hide();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            btnCargar.Visible = false;
            btnVolver.Visible = true;
            btnBuscar.Visible = false;
            btnAplicar.Visible = true;
            Limpiar();
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            btnCargar.Visible = true;
            btnVolver.Visible = false;
            btnBuscar.Visible = true;
            btnAplicar.Visible = false;
            CargarDatos();
            dtpFecha.CustomFormat = " ";
            Limpiar();
        }

        private void BtnAplicar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                con.Open();

                string sql = @"
            SELECT 
                idCarrera,
                nombre,
                DATE_FORMAT(fecha, '%Y-%m-%d') AS fecha,
                lugar,
                distancia,
                tipoCircuito,
                estado 
            FROM carreras
            WHERE 1=1 ";

                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;

                // Si el usuario selecciona una fecha
                if (dtpFecha.CustomFormat != " ")
                {
                    sql += " AND DATE(fecha) = @fecha";
                    cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.ToString("yyyy-MM-dd"));
                }

                cmd.CommandText = sql;

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            Limpiar();
        }

        private void DtpFecha_ValueChanged(object sender, EventArgs e)
        {
            dtpFecha.CustomFormat = "dd/MM/yyyy";
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                opcionesToolStripMenuItem.PerformClick(); // Ejecuta "Opciones"
            }
        }
    }
    
}
