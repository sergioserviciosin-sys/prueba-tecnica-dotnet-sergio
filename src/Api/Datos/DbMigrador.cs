using Microsoft.Data.SqlClient;

namespace Api.Datos;

public class DbMigrador
{
    private readonly string _sCadenaConexion;
    private readonly string _sCarpetaScripts;
    private readonly ILogger<DbMigrador> _logger;

    public DbMigrador(IConfiguration config, ILogger<DbMigrador> logger)
    {
        var sCadena = config.GetConnectionString("Default");

        if (string.IsNullOrWhiteSpace(sCadena))
        {
            throw new InvalidOperationException("Falta la cadena de conexion");
        }

        _sCadenaConexion = sCadena;
        _sCarpetaScripts = Path.Combine(AppContext.BaseDirectory, "db");
        _logger = logger;
    }

    public async Task EjecutarAsync()
    {
        await CrearBaseSiNoExisteAsync();

        await using var cnConexion = new SqlConnection(_sCadenaConexion);
        await cnConexion.OpenAsync();

        var hsAplicadas = await ObtenerVersionesAplicadasAsync(cnConexion);

        // se ordenan por orden alfabetico
        var lstArchivos = Directory.GetFiles(_sCarpetaScripts, "*.sql");
        Array.Sort(lstArchivos, StringComparer.Ordinal);

        foreach (var sArchivo in lstArchivos)
        {
            var sVersion = Path.GetFileNameWithoutExtension(sArchivo);

            if (hsAplicadas.Contains(sVersion))
            {
                continue;
            }

            await AplicarScriptAsync(cnConexion, sArchivo, sVersion);
        }
    }

    private async Task AplicarScriptAsync(SqlConnection cnConexion, string sArchivo, string sVersion)
    {
        _logger.LogInformation("Aplicando script {Version}", sVersion);

        var sSql = await File.ReadAllTextAsync(sArchivo);
        
        await using var tx = (SqlTransaction)await cnConexion.BeginTransactionAsync();

        try
        {
            await using (var cmdScript = new SqlCommand(sSql, cnConexion, tx))
            {
                await cmdScript.ExecuteNonQueryAsync();
            }

            var sInsertRegistro = "INSERT INTO MigracionesEsquemas (Version) VALUES (@Version)";

            await using (var cmdRegistro = new SqlCommand(sInsertRegistro, cnConexion, tx))
            {
                cmdRegistro.Parameters.AddWithValue("@Version", sVersion);
                await cmdRegistro.ExecuteNonQueryAsync();
            }

            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    private async Task CrearBaseSiNoExisteAsync()
    {
        var csbConexion = new SqlConnectionStringBuilder(_sCadenaConexion);
        var sNombreBase = csbConexion.InitialCatalog;

        csbConexion.InitialCatalog = "master";

        await using var cnMaster = new SqlConnection(csbConexion.ConnectionString);
        await cnMaster.OpenAsync();

        var sCrearBase = @"
            IF DB_ID(@Nombre) IS NULL
            BEGIN
                DECLARE @sSql NVARCHAR(300) = N'CREATE DATABASE ' + QUOTENAME(@Nombre);
                EXEC(@sSql);
            END";

        await using var cmdCrear = new SqlCommand(sCrearBase, cnMaster);
        cmdCrear.Parameters.AddWithValue("@Nombre", sNombreBase);
        await cmdCrear.ExecuteNonQueryAsync();
    }

    private static async Task<List<string>> ObtenerVersionesAplicadasAsync(SqlConnection cnConexion)
    {
        var hsVersiones = new List<string>();

        var sExisteTabla = "SELECT OBJECT_ID(N'MigracionesEsquemas')";

        await using (var cmdExiste = new SqlCommand(sExisteTabla, cnConexion))
        {
            var oResultado = await cmdExiste.ExecuteScalarAsync();

            if (oResultado == null || oResultado == DBNull.Value)
            {
                // La retornamos vacia porque no existe la tabla de las migraciones
                return hsVersiones;
            }
        }

        var sConsulta = "SELECT Version FROM MigracionesEsquemas";

        await using var cmdVersiones = new SqlCommand(sConsulta, cnConexion);
        await using var drLector = await cmdVersiones.ExecuteReaderAsync();

        while (await drLector.ReadAsync())
        {
            hsVersiones.Add(drLector.GetString(0));
        }

        return hsVersiones;
    }
}