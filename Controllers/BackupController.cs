using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient; 
using System.Data;
using System.Text;
using AspNetCoreActionResult = Microsoft.AspNetCore.Mvc.ActionResult;

public class BackupController : Controller
{
    private readonly string _connectionString = "Server=localhost;Database=udies;Uid=ustavideos;Pwd=0000"; 

    public AspNetCoreActionResult ExportTablesToCsv()
    {
        try
        {
            // Definir las tablas que se van a exportar.
            string[] tableNames = { "Estudiantes", "Rendimientos", "Materias", "EstadoAcademicos" , "Convenios", "EstadoSnies"};
            var csvBuilder = new StringBuilder();

            foreach (var tableName in tableNames)
            {
                // Consultar los datos de cada tabla.
                var dataTable = GetTableData(tableName);

                // Agregar los datos al CSV.
                csvBuilder.AppendLine($"Tabla: {tableName}");
                csvBuilder.AppendLine(DataTableToCsv(dataTable));
                csvBuilder.AppendLine(); // Línea en blanco entre tablas.
            }

            // Guardar el CSV en memoria.
            var csvBytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());

            // Retornar el archivo para descarga.
            return File(csvBytes, "text/csv", "Backup_Tablas.csv");
        }
        catch (Exception ex)
        {
            // Manejo de errores.
            return StatusCode(500, $"Error al exportar: {ex.Message}");
        }
    }

    private DataTable GetTableData(string tableName)
    {
        var dataTable = new DataTable();

        using (var connection = new MySqlConnection(_connectionString))
        {
            connection.Open();
            var query = $"SELECT * FROM {tableName}";
            using (var command = new MySqlCommand(query, connection))
            using (var adapter = new MySqlDataAdapter(command))
            {
                adapter.Fill(dataTable);
            }
        }

        return dataTable;
    }

    private string DataTableToCsv(DataTable dataTable)
    {
        var csvBuilder = new StringBuilder();

        // Agregar encabezados.
        for (int i = 0; i < dataTable.Columns.Count; i++)
        {
            csvBuilder.Append(dataTable.Columns[i].ColumnName);
            if (i < dataTable.Columns.Count - 1)
                csvBuilder.Append(";");
        }
        csvBuilder.AppendLine();

        // Agregar filas.
        foreach (DataRow row in dataTable.Rows)
        {
            for (int i = 0; i < dataTable.Columns.Count; i++)
            {
                csvBuilder.Append(row[i].ToString());
                if (i < dataTable.Columns.Count - 1)
                    csvBuilder.Append(";");
            }
            csvBuilder.AppendLine();
        }

        return csvBuilder.ToString();
    }
}
