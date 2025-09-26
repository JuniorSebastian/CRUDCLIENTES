using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CRUDCLIENTES
{
    public partial class ClienteForm : Window
    {
        private ClienteDAL clienteDAL;
        private Cliente clienteActual;
        private bool esEdicion = false;
        private bool suppressTextChanged = false; // Para evitar recursividad en TextChanged

        // Constructor para agregar nuevo cliente
        public ClienteForm()
        {
            InitializeComponent();
            clienteDAL = new ClienteDAL();
            this.Title = "Agregar Nuevo Cliente";
            esEdicion = false;

            // Enfocar el primer campo al cargar
            Loaded += (s, e) => txtIdCliente.Focus();
        }

        // Constructor para editar cliente existente
        public ClienteForm(Cliente cliente)
        {
            InitializeComponent();
            clienteDAL = new ClienteDAL();
            clienteActual = cliente;
            this.Title = "Modificar Cliente: " + cliente.IdCliente;
            esEdicion = true;
            CargarDatosCliente();

            // Enfocar nombre compañía después de cargar
            Loaded += (s, e) =>
            {
                txtNombreCompania.Focus();
                txtNombreCompania.SelectAll();
            };
        }

        private void CargarDatosCliente()
        {
            if (clienteActual != null)
            {
                txtIdCliente.Text = clienteActual.IdCliente;
                txtIdCliente.IsReadOnly = true;
                txtIdCliente.Background = Brushes.LightGray;

                txtNombreCompania.Text = clienteActual.NombreCompañia ?? "";
                txtNombreContacto.Text = clienteActual.NombreContacto ?? "";
                txtCargoContacto.Text = clienteActual.CargoContacto ?? "";
                txtDireccion.Text = clienteActual.Direccion ?? "";
                txtCiudad.Text = clienteActual.Ciudad ?? "";
                txtRegion.Text = clienteActual.Region ?? "";
                txtCodPostal.Text = clienteActual.CodPostal ?? "";
                txtPais.Text = clienteActual.Pais ?? "";
                txtTelefono.Text = clienteActual.Telefono ?? "";
                txtFax.Text = clienteActual.Fax ?? "";
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtIdCliente.Text))
            {
                MessageBox.Show("El ID del cliente es obligatorio", "Error de Validación",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdCliente.Focus();
                return false;
            }

            if (txtIdCliente.Text.Trim().Length > 5)
            {
                MessageBox.Show("El ID del cliente no puede tener más de 5 caracteres",
                              "Error de Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtIdCliente.Focus();
                txtIdCliente.SelectAll();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCompania.Text))
            {
                MessageBox.Show("El nombre de la compañía es obligatorio", "Error de Validación",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                txtNombreCompania.Focus();
                return false;
            }

            if (!esEdicion)
            {
                Cliente clienteExistente = clienteDAL.ObtenerClientePorId(txtIdCliente.Text.Trim().ToUpper());
                if (clienteExistente != null)
                {
                    MessageBox.Show("Ya existe un cliente con este ID. Por favor, use otro ID.",
                                  "Error de Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtIdCliente.Focus();
                    txtIdCliente.SelectAll();
                    return false;
                }
            }

            return true;
        }

        private Cliente CrearClienteDesdeFormulario()
        {
            return new Cliente
            {
                IdCliente = txtIdCliente.Text.Trim().ToUpper(),
                NombreCompañia = txtNombreCompania.Text.Trim(),
                NombreContacto = string.IsNullOrWhiteSpace(txtNombreContacto.Text) ? "" : txtNombreContacto.Text.Trim(),
                CargoContacto = string.IsNullOrWhiteSpace(txtCargoContacto.Text) ? "" : txtCargoContacto.Text.Trim(),
                Direccion = string.IsNullOrWhiteSpace(txtDireccion.Text) ? "" : txtDireccion.Text.Trim(),
                Ciudad = string.IsNullOrWhiteSpace(txtCiudad.Text) ? "" : txtCiudad.Text.Trim(),
                Region = string.IsNullOrWhiteSpace(txtRegion.Text) ? "" : txtRegion.Text.Trim(),
                CodPostal = string.IsNullOrWhiteSpace(txtCodPostal.Text) ? "" : txtCodPostal.Text.Trim(),
                Pais = string.IsNullOrWhiteSpace(txtPais.Text) ? "" : txtPais.Text.Trim(),
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? "" : txtTelefono.Text.Trim(),
                Fax = string.IsNullOrWhiteSpace(txtFax.Text) ? "" : txtFax.Text.Trim()
            };
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidarDatos())
                return;

            btnGuardar.IsEnabled = false;

            try
            {
                Cliente cliente = CrearClienteDesdeFormulario();
                bool exito = false;

                if (esEdicion)
                {
                    exito = clienteDAL.ActualizarCliente(cliente);
                    if (exito)
                        MessageBox.Show("Cliente actualizado correctamente", "Éxito",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    exito = clienteDAL.AgregarCliente(cliente);
                    if (exito)
                        MessageBox.Show("Cliente agregado correctamente", "Éxito",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                }

                if (exito)
                {
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    btnGuardar.IsEnabled = true;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                btnGuardar.IsEnabled = true;
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "¿Está seguro de que desea cancelar? Se perderán los cambios no guardados.",
                "Confirmar Cancelación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }

        private void txtIdCliente_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (esEdicion) return; // No modificar si estamos editando

            if (suppressTextChanged) return;

            suppressTextChanged = true;

            int selStart = txtIdCliente.SelectionStart;
            txtIdCliente.Text = txtIdCliente.Text.ToUpper();
            txtIdCliente.SelectionStart = selStart;

            suppressTextChanged = false;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
            {
                btnGuardar_Click(null, null);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                btnCancelar_Click(null, null);
                e.Handled = true;
            }

            base.OnKeyDown(e);
        }
    }
}
