using Microsoft.Data.SqlClient;

namespace Api.Datos;

public class FabricaConexion
{
    private readonly string _sCadenaConexion;

    public FabricaConexion(IConfiguration config)
    {
        var sCadena = config.GetConnectionString("Default");

        if (string.IsNullOrWhiteSpace(sCadena))
        {
            throw new InvalidOperationException("Falta la cadena de conexion");
        }

        _sCadenaConexion = sCadena;
    }

    public SqlConnection Crear()
    {
        return new SqlConnection(_sCadenaConexion);
    }
}