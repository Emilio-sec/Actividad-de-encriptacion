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
    public partial class frnLogin : UserControl
    {
        public frnLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!(string.IsNullOrEmpty(txtCorreoElectronico.Text) || string.IsNullOrEmpty(txtContrasenia.Text)))
            {
                string correo = txtCorreoElectronico.Text;
                string contrasenia = txtContrasenia.Text;
                Usuario usuario = new Usuario();
                if(usuario.VerificarLogin(correo, contrasenia))
                {
                    MessageBox.Show("Inicio de sesión exitoso");
                    Dashboard dashboard = new Dashboard();
                    Form parentForm = this.FindForm();
                    if (parentForm != null)
                    {
                        parentForm.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Datos incorrectos.");
                    }
                }
                else
                {
                    MessageBox.Show("Correo o contraseña incorrectos");
                }
            }
            else
            {
                MessageBox.Show("Por favor, complete todos los campos.");
            }
        }
    }
}
