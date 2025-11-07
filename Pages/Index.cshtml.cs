using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

public class IndexModel : PageModel
{
    private readonly IConfiguration _configuration;

    public IndexModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty] public string Nombre { get; set; }
    [BindProperty] public string Apellido { get; set; }
    [BindProperty] public string Email { get; set; }
    [BindProperty] public string Telefono { get; set; }
    [BindProperty] public string Direccion { get; set; }
    [BindProperty] public string Contrasena { get; set; }

    public string Mensaje { get; set; }

    public void OnGet() { }

    public void OnPost()
    {
        string connectionString = _configuration.GetConnectionString("EmpresaDB");

        try
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO clientes 
                                (nombre, apellido, correo, telefono, direccion, fecha_registro) 
                                VALUES (@nombre, @apellido, @correo, @telefono, @direccion, NOW())";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", Nombre);
                    command.Parameters.AddWithValue("@apellido", Apellido);
                    command.Parameters.AddWithValue("@correo", Email);
                    command.Parameters.AddWithValue("@telefono", Telefono);
                    command.Parameters.AddWithValue("@direccion", Direccion);

                    int result = command.ExecuteNonQuery();
                    Mensaje = result > 0 ? "Registro exitoso 🎉" : "Error al registrar.";
                }
            }
        }
        catch (Exception ex)
        {
            Mensaje = "Error de conexión: " + ex.Message;
        }
    }
}