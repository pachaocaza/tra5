using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace tra5
{
    public partial class FormParticipantes : Form
    {

        //readonly string cadena = "Server=localhost;Database=control-carreras;Uid=root;Pwd=;";
        int seleccionadoID = 0;

        public FormParticipantes()
        {
            InitializeComponent();

            CargarParticipantes();

            CargarCarreras();

            Limpiar();


        }

        private void CargarCarreras()

        {

            MySqlConnection con = new MySqlConnection(Conexion.cadena);
            try
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT idCarrera, nombre FROM carreras", con);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                    da.Fill(dt);

                cxbCarrera.DataSource = dt;
                cxbCarrera.DisplayMember = "nombre";
                cxbCarrera.ValueMember = "idCarrera";
                cxbCarrera.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            finally
            {
                con.Close();
            }
        }

        void CargarParticipantes()
        {
            

            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                string query = @"
                SELECT idParticipante, id_Carrera, nombreCiclista, DNI, edad, equipo, categoria, tiempoFinal, posicion 
                FROM participante
                ORDER BY posicion ASC";


                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataParticipantes.DataSource = dt;
            }
        }


        private void FormParticipantes_Load(object sender, EventArgs e)
        {
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            if (cxbCarrera.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una carrera.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del ciclista.");
                return;
            }

            if (string.IsNullOrWhiteSpace(mkbxDNI.Text) || !mkbxDNI.MaskFull)
            {
                MessageBox.Show("Ingrese un DNI válido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(mkbxEdad.Text))
            {
                MessageBox.Show("Ingrese la edad.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEquipo.Text))
            {
                MessageBox.Show("Ingrese el equipo.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cxbCategoria.Text))
            {
                MessageBox.Show("Seleccione una categoría.");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                con.Open();

               
                string insertSql = @"
            INSERT INTO participante 
            (id_Carrera, nombreCiclista, DNI, edad, equipo, categoria, tiempoFinal)
            VALUES (@idc, @nom, @dni, @edad, @eq, @cat, @tmp)";

                MySqlCommand cmdInsert = new MySqlCommand(insertSql, con);

                cmdInsert.Parameters.AddWithValue("@idc", cxbCarrera.SelectedValue);
                cmdInsert.Parameters.AddWithValue("@nom", txtNombre.Text);
                cmdInsert.Parameters.AddWithValue("@dni", mkbxDNI.Text);
                cmdInsert.Parameters.AddWithValue("@edad", mkbxEdad.Text);
                cmdInsert.Parameters.AddWithValue("@eq", txtEquipo.Text);
                cmdInsert.Parameters.AddWithValue("@cat", cxbCategoria.Text);
                cmdInsert.Parameters.AddWithValue("@tmp", mtbxTiempo.Text);
                
                cmdInsert.ExecuteNonQuery();

                RecalcularPosiciones((int)cxbCarrera.SelectedValue);

                CargarParticipantes();

                Limpiar();


            }
        }
        void RecalcularPosiciones(int idCarrera)
        {

            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                con.Open();

                string selectSql = @"
            SELECT idParticipante
            FROM participante
            WHERE id_Carrera = @id
            ORDER BY STR_TO_DATE(tiempoFinal, '%H:%i:%s') ASC";

                MySqlCommand cmdSel = new MySqlCommand(selectSql, con);
                cmdSel.Parameters.AddWithValue("@id", idCarrera);

                List<int> lista = new List<int>();

                using (var rd = cmdSel.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(rd.GetInt32("idParticipante"));
                    }
                }

                int pos = 1;
                foreach (int id in lista)
                {
                    string updSql = "UPDATE participante SET posicion=@p WHERE idParticipante=@id";
                    MySqlCommand cmdUpd = new MySqlCommand(updSql, con);
                    cmdUpd.Parameters.AddWithValue("@p", pos);
                    cmdUpd.Parameters.AddWithValue("@id", id);
                    cmdUpd.ExecuteNonQuery();
                    pos++;
                }
            }
            Limpiar();
        }


        void Limpiar()
        {
            txtNombre.Text = "";
            mkbxDNI.Text = "";
            txtEquipo.Text = "";
            mkbxEdad.Text = "";
        }


        private void BtnEditar_Click_1(object sender, EventArgs e)
        {
            if (seleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                con.Open();

                string sql = "UPDATE participante SET id_Carrera=@idc, nombreCiclista=@nom, DNI=@dni, " +
                             "edad=@edad, equipo=@eq, categoria=@cat, tiempoFinal=@tmp WHERE idParticipante=@id";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", seleccionadoID);
                cmd.Parameters.AddWithValue("@idc", cxbCarrera.SelectedValue);
                cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                cmd.Parameters.AddWithValue("@dni", mkbxDNI.Text);
                cmd.Parameters.AddWithValue("@edad", mkbxEdad.Text);
                cmd.Parameters.AddWithValue("@eq", txtEquipo.Text);
                cmd.Parameters.AddWithValue("@cat", cxbCategoria.Text);
                cmd.Parameters.AddWithValue("@tmp", mtbxTiempo.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Participante modificado correctamente.");
            }
            RecalcularPosiciones((int)cxbCarrera.SelectedValue);
            CargarParticipantes();
            Limpiar();
            seleccionadoID = 0;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionadoID == 0)
            {
                MessageBox.Show("Seleccione un registro");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                con.Open();

                string sql = "DELETE FROM participante WHERE idParticipante=@id";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", seleccionadoID);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Participante eliminado correctamente.");
            }

            CargarParticipantes();
            Limpiar();
            seleccionadoID = 0;

        }

        private void DataParticipantes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dataParticipantes.Rows[e.RowIndex].IsNewRow)
                return;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dataParticipantes.Rows[e.RowIndex];

                seleccionadoID = Convert.ToInt32(fila.Cells["idParticipante"].Value);

                cxbCarrera.SelectedValue = fila.Cells["id_Carrera"].Value;
                txtNombre.Text = fila.Cells["nombreCiclista"].Value.ToString();
                mkbxDNI.Text = fila.Cells["DNI"].Value.ToString();
                mkbxEdad.Text = fila.Cells["edad"].Value.ToString();
                txtEquipo.Text = fila.Cells["equipo"].Value.ToString();
                cxbCategoria.Text = fila.Cells["categoria"].Value.ToString();
                mtbxTiempo.Text = fila.Cells["tiempoFinal"].Value.ToString();
            }

        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            btnCargar.Visible = false;
            btnVolver.Visible = true;
            btnBuscar.Visible = false;
            btnAplicar.Visible = true;

            cxbCategoria.Items.Insert(0, "Todas");
            cxbCategoria.SelectedIndex = 0;
 
           
            DataTable dt = (DataTable)cxbCarrera.DataSource;
            if (dt.Rows[0]["idCarrera"].ToString() != "0")
            {
                DataRow fila = dt.NewRow();
                fila["idCarrera"] = 0;
                fila["nombre"] = "Todas";
                dt.Rows.InsertAt(fila, 0);
            }
            cxbCarrera.SelectedIndex = 0;
        }

        private void BtnVolver_Click(object sender, EventArgs e)
        {
            btnCargar.Visible = true;
            btnVolver.Visible = false;
            btnBuscar.Visible = true;
            btnAplicar.Visible = false;
            CargarParticipantes();

        }

        private void BtnAplicar_Click(object sender, EventArgs e)
        {
            using (MySqlConnection con = new MySqlConnection(Conexion.cadena))
            {
                con.Open();

                string sql = @"
                SELECT 
                    p.idParticipante,
                    p.id_Carrera,
                    p.nombreCiclista,
                    p.DNI,
                    p.edad,
                    p.equipo,
                    p.categoria,
                    p.tiempoFinal,
                    p.posicion
                FROM participante p
                INNER JOIN carreras c ON p.id_Carrera = c.idCarrera
                WHERE 1=1";

                MySqlCommand cmd = new MySqlCommand
                {
                    Connection = con
                };

                if (Convert.ToInt32(cxbCarrera.SelectedValue) != 0)
                {
                    sql += " AND p.id_Carrera = @carrera";
                    cmd.Parameters.AddWithValue("@carrera", cxbCarrera.SelectedValue);
                }



               
                if (cxbCategoria.Text != "Todas")
                {
                    sql += " AND p.categoria = @cat";
                    cmd.Parameters.AddWithValue("@cat", cxbCategoria.Text);
                }


                
                

                


                cmd.CommandText = sql;

                cmd.CommandText = sql;

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataParticipantes.DataSource = dt;
            }

        }

        private void DtpFecha_ValueChanged(object sender, EventArgs e)
        {
        }

        private void CarrerasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ParticipantesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void OpcionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMenu frm = new FormMenu();
            frm.Show();
            this.Hide();
        }

        private void FormParticipantes_KeyDown(object sender, KeyEventArgs e)
        {
        
            if (e.KeyCode == Keys.Escape)
            {
                opcionesToolStripMenuItem.PerformClick(); // Ejecuta "Opciones"
            }
          

        }
    }
}
