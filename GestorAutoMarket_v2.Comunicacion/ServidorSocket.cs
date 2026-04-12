using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using GestorAutoMarket_v2.Entidades;
using GestorAutoMarket_v2.LogicaNegocios;

namespace GestorAutoMarket_v2.Comunicacion
{
    public class InfoCliente
    {
        public TcpClient Conexion { get; set; }

        public string Nombre { get; set; }

        public InfoCliente(TcpClient conexion, string nombre)
        {
            Conexion = conexion;
            Nombre = nombre;
        }
    }

    public class ServidorSocket
    {
        private const string IP_SERVIDOR = "127.0.0.1";
        private const int PUERTO_SERVIDOR = 5000;

        private const int MAX_CLIENTES = 5;

        private TcpListener? servidor;

        private Thread? hiloEscucha;

        public bool servidorActivo = false;

        private List<InfoCliente> clientesConectados;

        public event Action<string> NuevaBitacora;
        public event Action<string> ClienteConectado;
        public event Action<string> ClienteDesconectado;

        public ServidorSocket()
        {
            clientesConectados = new List<InfoCliente>();
        }

        public void IniciarServidor()
        {
            try
            {
                servidor = new TcpListener(IPAddress.Parse(IP_SERVIDOR), PUERTO_SERVIDOR);
                servidor.Start();
                servidorActivo = true;
                hiloEscucha = new Thread(EscucharConexiones);
                hiloEscucha.IsBackground = true;
                hiloEscucha.Start();
                NuevaBitacora?.Invoke($"Servidor iniciado en {IP_SERVIDOR}:{PUERTO_SERVIDOR}");
                NuevaBitacora?.Invoke($"Maximo clientes {MAX_CLIENTES}");
            }
            catch (Exception ex)
            {
                NuevaBitacora?.Invoke($"Error al iniciar el servidor: {ex.Message}");
            }
        }
        public void EscucharConexiones()
        {
            try
            {
                while (servidorActivo)
                {
                    TcpClient cliente = servidor!.AcceptTcpClient();
                    if (clientesConectados.Count >= MAX_CLIENTES)
                    {
                        NuevaBitacora?.Invoke($"Conexion rechazada: Maximo de clientes {MAX_CLIENTES} alcanzado.");
                        cliente.Close();
                    }
                    Thread hiloCliente = new Thread(() => AtenderCliente(cliente));
                    hiloCliente.IsBackground = true;
                    hiloCliente.Start();
                }
            }
            catch (Exception ex)
            {
                NuevaBitacora?.Invoke($"Error al escuchar conexiones: {ex.Message}");
                Console.WriteLine(ex.ToString());
            }
        }

        private void AtenderCliente(TcpClient cliente)
        {
            NetworkStream? stream = null;
            string nombreCliente = "Desconocido";
            InfoCliente? infoCliente = null;

            try
            {
                stream = cliente.GetStream();

                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true })
                {
                 
                    string? linea = reader.ReadLine();
                    if (!string.IsNullOrEmpty(linea))
                    {
                        Mensaje? msg = JsonConvert.DeserializeObject<Mensaje>(linea);

                        if (msg?.Accion == "CONECTAR")
                        {
                            nombreCliente = msg.Datos ?? "Cliente Anónimo";

                            infoCliente = new InfoCliente(cliente, nombreCliente);
                            clientesConectados.Add(infoCliente);

                            NuevaBitacora?.Invoke($"Cliente '{nombreCliente}' conectado. Total: {clientesConectados.Count}/{MAX_CLIENTES}");
                            ClienteConectado?.Invoke(nombreCliente);

                            
                            var respuesta = new Mensaje("Ok", "Conexion", $"Bienvenido {nombreCliente}!");
                            writer.WriteLine(JsonConvert.SerializeObject(respuesta));
                        }
                    }

                  
                    while (cliente.Connected && servidorActivo)
                    {
                        string? mensajeJson = reader.ReadLine();
                        if (string.IsNullOrEmpty(mensajeJson)) break;

                        NuevaBitacora?.Invoke($"Mensaje recibido de '{nombreCliente}'");

                        Mensaje? mensaje = JsonConvert.DeserializeObject<Mensaje>(mensajeJson);
                        if (mensaje != null)
                        {
                            Mensaje respuesta = ProcesarMensaje(mensaje);
                            writer.WriteLine(JsonConvert.SerializeObject(respuesta));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                NuevaBitacora?.Invoke($"Error con cliente '{nombreCliente}': {ex.Message}");
            }
            finally
            {
                if (infoCliente != null)
                    clientesConectados.Remove(infoCliente);

                cliente.Close();
                NuevaBitacora?.Invoke($"Cliente '{nombreCliente}' desconectado.");
                ClienteDesconectado?.Invoke(nombreCliente);
            }
        }

        private Mensaje ProcesarMensaje(Mensaje mensaje)
        {
            var respuesta = new Mensaje();

            try
            {
                switch (mensaje.Tipo)
                {
                    case "CategoriaVehiculo":
                        if (mensaje.Accion == "INSERTAR")
                        {
                            var categoria = JsonConvert.DeserializeObject<CategoriaVehiculo>(mensaje.Datos);
                            if (categoria != null)
                            {
                                bool exito = CategoriaVehiculoLN.AddCategoriaVehiculo(categoria);
                                respuesta.Accion = exito ? "Ok" : "Error";
                                respuesta.Tipo = "CategoriaVehiculo";
                                respuesta.Datos = exito ? "Categoría insertada correctamente." : "Error al insertar categoría.";
                            }
                        }
                        else if (mensaje.Accion == "OBTENER")
                        {
                            var categorias = CategoriaVehiculoLN.GetCategoriasVehiculo();
                            respuesta.Accion = "Ok";
                            respuesta.Tipo = "CategoriaVehiculo";
                            respuesta.Datos = JsonConvert.SerializeObject(categorias);
                        }
                        break;

                    case "Cliente":
                        if (mensaje.Accion == "INSERTAR")
                        {
                            var cliente = JsonConvert.DeserializeObject<Cliente>(mensaje.Datos);
                            if (cliente != null)
                            {
                                bool exito = ClienteLN.AddCliente(cliente);
                                respuesta.Accion = exito ? "Ok" : "Error";
                                respuesta.Tipo = "Cliente";
                                respuesta.Datos = exito ? "Cliente insertado correctamente." : "Error al insertar cliente.";
                            }
                        }
                        else if (mensaje.Accion == "OBTENER")
                        {
                            var clientes = ClienteLN.GetClientes();
                            respuesta.Accion = "Ok";
                            respuesta.Tipo = "Cliente";
                            respuesta.Datos = JsonConvert.SerializeObject(clientes);
                        }
                        break;

                    default:
                        respuesta.Accion = "Error";
                        respuesta.Datos = "Tipo de mensaje no soportado.";
                        break;
                }
            }
            catch (Exception ex)
            {
                respuesta.Accion = "Error";
                respuesta.Datos = $"Error procesando mensaje: {ex.Message}";
            }

            return respuesta;
        }

        public void DetenerServidor()
        {
            servidorActivo = false;
            servidor?.Stop();
            NuevaBitacora?.Invoke("Servidor detenido.");
        }

    }

}
