namespace CRUDCLIENTES
{
    public class Cliente
    {
        public string IdCliente { get; set; }
        public string NombreCompañia { get; set; }
        public string NombreContacto { get; set; }
        public string CargoContacto { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Region { get; set; }
        public string CodPostal { get; set; }
        public string Pais { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }

        public Cliente()
        {
            // Inicializar propiedades con valores vacíos para evitar nulls
            IdCliente = "";
            NombreCompañia = "";
            NombreContacto = "";
            CargoContacto = "";
            Direccion = "";
            Ciudad = "";
            Region = "";
            CodPostal = "";
            Pais = "";
            Telefono = "";
            Fax = "";
        }

        public Cliente(string idCliente, string nombreCompañia, string nombreContacto,
                      string cargoContacto, string direccion, string ciudad, string region,
                      string codPostal, string pais, string telefono, string fax)
        {
            IdCliente = idCliente ?? "";
            NombreCompañia = nombreCompañia ?? "";
            NombreContacto = nombreContacto ?? "";
            CargoContacto = cargoContacto ?? "";
            Direccion = direccion ?? "";
            Ciudad = ciudad ?? "";
            Region = region ?? "";
            CodPostal = codPostal ?? "";
            Pais = pais ?? "";
            Telefono = telefono ?? "";
            Fax = fax ?? "";
        }
    }
}