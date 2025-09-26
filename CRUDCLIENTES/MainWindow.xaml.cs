using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CRUDCLIENTES
{
    public partial class MainWindow : Window
    {
        private ClienteDAL clienteDAL;
        private Cliente clienteSeleccionado;

        public MainWindow()
        {
            InitializeComponent();
            clienteDAL = new ClienteDAL();
            CargarClientes();

            if (DatabaseConnection.TestConnection())
            {
                MessageBox.Show("Conexión exitosa a la base de datos Neptuno", "Conexión",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CargarClientes()
        {
            // Solo traer clientes que no están "eliminados" (activos)
            List<Cliente> clientes = clienteDAL.ObtenerClientesActivos(); // Cambia aquí si tienes este método
            dgClientes.ItemsSource = clientes;

            // Reset botones y selección
            clienteSeleccionado = null;
            btnModificar.IsEnabled = false;
            btnEliminar.IsEnabled = false;
        }

        private void dgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem != null)
            {
                clienteSeleccionado = (Cliente)dgClientes.SelectedItem;
                btnModificar.IsEnabled = true;
                btnEliminar.IsEnabled = true;
            }
            else
            {
                clienteSeleccionado = null;
                btnModificar.IsEnabled = false;
                btnEliminar.IsEnabled = false;
            }
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            ClienteForm form = new ClienteForm();
            form.Owner = this;
            if (form.ShowDialog() == true)
            {
                CargarClientes();
                MessageBox.Show("Cliente agregado exitosamente", "Éxito",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnModificar_Click(object sender, RoutedEventArgs e)
        {
            if (clienteSeleccionado != null)
            {
                ClienteForm form = new ClienteForm(clienteSeleccionado);
                form.Owner = this;
                if (form.ShowDialog() == true)
                {
                    CargarClientes();
                    MessageBox.Show("Cliente actualizado exitosamente", "Éxito",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (clienteSeleccionado != null)
            {
                // Mensaje adaptado a eliminación lógica
                MessageBoxResult result = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar lógicamente al cliente?\n\n" +
                    $"ID: {clienteSeleccionado.IdCliente}\n" +
                    $"Compañía: {clienteSeleccionado.NombreCompañia}\n\n" +
                    $"Esta acción marcará al cliente como eliminado y no será visible en la lista.",
                    "Confirmar Eliminación Lógica",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        string mensaje;
                        bool eliminado = clienteDAL.EliminarCliente(clienteSeleccionado.IdCliente, out mensaje);

                        if (eliminado)
                        {
                            MessageBox.Show(mensaje, "Cliente Eliminado",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                            CargarClientes();
                            dgClientes.SelectedItem = null;
                        }
                        else
                        {
                            MessageBox.Show(mensaje, "No se pudo eliminar",
                                          MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    catch (System.Exception ex)
                    {
                        MessageBox.Show($"Error al eliminar cliente: {ex.Message}", "Error",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un cliente para eliminar.", "Selección Requerida",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            CargarClientes();
            txtBuscar.Text = "";
            dgClientes.SelectedItem = null;
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string termino = txtBuscar.Text.Trim();
            List<Cliente> clientesEncontrados = clienteDAL.BuscarClientes(termino);
            dgClientes.ItemsSource = clientesEncontrados;

            if (clientesEncontrados.Count == 0)
            {
                MessageBox.Show("No se encontraron clientes con el término de búsqueda especificado.",
                              "Búsqueda", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnMostrarTodos_Click(object sender, RoutedEventArgs e)
        {
            CargarClientes();
            txtBuscar.Text = "";
        }
    }
}
