using System.Data.SQLite;
using crud_sql_lite.Modelo;
using crud_sql_lite.Logica;


namespace crud_sql_lite
{
    public partial class Form1 : Form
    {
        // Conexión simple y directa
        string connectionString = "Data Source=testDB.db;Version=3;";

        public Form1()
        {
            InitializeComponent();
            show_persons();

        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            Person obj = new Person()
            {
                Name = txtnombre.Text,
                LastName = txtapellido.Text,
                Phone = txttelefono.Text
            };

            bool respuesta = PersonLogica.Instancia.Save(obj);

            if (respuesta)
            {
                clear_fields();
                show_persons();
            }

        }

        public void clear_fields()
        {
            txtidpersona.Text = "";
            txtnombre.Text = "";
            txtapellido.Text = "";
            txttelefono.Text = "";
            txtnombre.Focus();
        }

        public void show_persons()
        {
            dgvperson.DataSource = null;
            dgvperson.DataSource = PersonLogica.Instancia.Listar();
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            Person obj = new Person()
            {
                IdPerson = int.Parse(txtidpersona.Text),
                Name = txtnombre.Text,
                LastName = txtapellido.Text,
                Phone = txttelefono.Text
            };

            bool respuesta = PersonLogica.Instancia.Update(obj);

            if (respuesta)
            {
                clear_fields();
                show_persons();
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            Person obj = new Person()
            {
                IdPerson = int.Parse(txtidpersona.Text)
            };

            bool respuesta = PersonLogica.Instancia.Delete(obj);

            if (respuesta)
            {
                clear_fields();
                show_persons();
            }
        }
    }
}
