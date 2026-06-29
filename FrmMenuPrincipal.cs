using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaGestion
{
    public partial class FrmMenuPrincipal : Form
    {
        // Constructor del formulario (obligatorio)
        public FrmMenuPrincipal()
        {
            InitializeComponent();
        }

        // Evento que se ejecuta automáticamente al abrir el menú
        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            // Configuración inicial del formulario
            this.Text = "Sistema de Gestión - Menú Principal";
            this.WindowState = FormWindowState.Maximized; // Se abre en pantalla completa
        }

        // Botón: Gestión de Productos
        private void bntGestionProductos_Click(object sender, EventArgs e)
        {
            try
            {
                FrmGestionProductos formProductos = new FrmGestionProductos();
                formProductos.ShowDialog(); // Abre como ventana independiente
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la gestión de productos:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón: Gestión de Usuarios
        private void btnGestionUsuarios_Click(object sender, EventArgs e)
        {
            try
            {
                FrmGestionUsuarios formUsuarios = new FrmGestionUsuarios();
                formUsuarios.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la gestión de usuarios:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Botón: Cerrar sesión y volver al inicio de sesión
        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FrmLogin formLogin = new FrmLogin();
            formLogin.Show();
            this.Close(); // Cierra el menú principal
        }

        // Botón: Salir completamente del sistema
        private void btnSalirSistema_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Estás seguro que deseas salir?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit(); // Cierra toda la aplicación
            }
        }
    }
}