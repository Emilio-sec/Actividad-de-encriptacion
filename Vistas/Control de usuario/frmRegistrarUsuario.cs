using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelo;

namespace Vistas.Control_de_usuario
{
    public partial class frmRegistrarUsuario : UserControl
    {
        public frmRegistrarUsuario()
        {
            InitializeComponent();
        }
        private void cargarRoles()
        {
            cmbRoles.DataSource = null;
            cmbRoles.DataSource = Usuario.cargarRoles();
            cmbRoles.DisplayMember = "NombreRol";
            cmbRoles.ValueMember = "IdRol";
        }

        private void frmRegistrarUsuario_Load(object sender, EventArgs e)
        {
            cargarRoles();
        }

        private void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            Usuario user = new Usuario();
            user.Nombre = txtNombre.Text;
            user.Email = txtCorreoElectronico.Text;
            user.Clave=BCrypt.Net.BCrypt.HashPassword(txtContrasenia.Text);
            user.RolId = Convert.ToInt32(cmbRoles.SelectedValue);
            if (user.RegistrarUsuario() == true)
            {
                MessageBox.Show("Usuario registrado con éxito");
                txtNombre.Text = "";
                txtCorreoElectronico.Text = "";
                txtContrasenia.Text = "";
                cargarRoles();
            }
        }
    }
}
