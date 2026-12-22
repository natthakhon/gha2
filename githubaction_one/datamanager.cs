
using Microsoft.Data.SqlClient;
using System.Text.Json;
namespace githubaction_one
{
    public class datamanager
    {
        public async Task<string> GetData(string constr)
        {
            var students = new List<object>();
            using (SqlConnection connection = new SqlConnection(constr))
            {                
                await connection.OpenAsync();
                string query = "SELECT top 10 firstname,lastname FROM [Students].[dbo].[Students]";
                using var command = new SqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    students.Add(new
                    {
                        FirstName = reader.GetString(0),
                        LastName = reader.GetString(1)
                    });
                }
            }
            return JsonSerializer.Serialize(students);
        }
    }
}
