using GestorAutoMarket_v2.Comunicacion;
using System;
using System.Windows.Forms;

namespace GestorAutoMarket_v2.Servidor
{
    public partial class FrmServidor : Form
    {
        private ServidorSocket servidorSocket;

        public FrmServidor()
        {
            InitializeComponent();
            servidorSocket = new ServidorSocket();

            // Suscribirse a los eventos del servidor
            servidorSocket.NuevaBitacora += AgregarALaBitacora;
            servidorSocket.ClienteConectado += ClienteConectadoHandler;
            servidorSocket.ClienteDesconectado += ClienteDesconectadoHandler;
        }

        private void AgregarALaBitacora(string mensaje)
        {
            if (tBxBitacora.InvokeRequired)
            {
                tBxBitacora.Invoke(new Action(() => AgregarALaBitacora(mensaje)));
            }
            else
            {
                tBxBitacora.AppendText($"[{DateTime.Now:HH:mm:ss}] {mensaje}\r\n");
            }
        }

        private void ClienteConectadoHandler(string nombre)
        {
            AgregarALaBitacora($"Cliente conectado: {nombre}");
            ActualizarListaClientes();
        }

        private void ClienteDesconectadoHandler(string nombre)
        {
            AgregarALaBitacora($"Cliente desconectado: {nombre}");
            ActualizarListaClientes();
        }

        private void ActualizarListaClientes()
        {
            // Despues
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            servidorSocket.IniciarServidor();
            btnConectar.Enabled = false;
            btnDesconectar.Enabled = true;
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            // TODO: Implementar detención del servidor
            MessageBox.Show("Detener servidor - Pendiente de implementar");
        }

        private void FrmServidor_Load(object sender, EventArgs e)
        {
            btnDesconectar.Enabled = false;
        }
    }
}