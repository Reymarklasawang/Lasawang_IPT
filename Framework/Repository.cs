using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using GarbageBinWPF.Domain.Models;

namespace GarbageBinWPF.Framework
{
    public class Repository
    {
        private readonly string _connectionString;

        public Repository()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("AppSettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is empty.");
        }

        // Insert a single domain model record (Name, Location)
        public void Add(GarbageModels model)
        {
            if (model is null) throw new ArgumentNullException(nameof(model));

            using IDbConnection connection = CreateConnection();
            connection.Open();

            using IDbCommand command = connection.CreateCommand();
            command.CommandText = "INSERT INTO Garbage (Name, Location) VALUES (@Name, @Location)";

            var p1 = command.CreateParameter();
            p1.ParameterName = "@Name";
            p1.Value = model.Name;
            command.Parameters.Add(p1);

            var p2 = command.CreateParameter();
            p2.ParameterName = "@Location";
            p2.Value = model.Location;
            command.Parameters.Add(p2);

            command.ExecuteNonQuery();
        }

        // Return all records as domain models
        public IEnumerable<GarbageModels> GetAll()
        {
            var results = new List<GarbageModels>();

            using IDbConnection connection = CreateConnection();
            connection.Open();

            using IDbCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Location FROM Garbage";

            using IDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                var model = new GarbageModels
                {
                    Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                    Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    Location = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
                };

                results.Add(model);
            }

            return results;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}