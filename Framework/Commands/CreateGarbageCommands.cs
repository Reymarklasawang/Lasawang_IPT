using System.Data;
using System.Data.SqlClient;
using GarbageBinWPF.Framework.Parameters;

namespace GarbageBinWPF.Framework.Commands
{
    public class CreateGarbageCommands
    {
        private readonly Repository _repository;

        public CreateGarbageCommands()
        {
            _repository = new Repository();
        }

        public void Execute(string name, string location)
        {
            using (IDbConnection connection = _repository.CreateConnection())
            {
                connection.Open();

                using (IDbCommand command = connection.CreateCommand())
                {
                    command.CommandText = "INSERT INTO Garbage (Name, Location) VALUES (@Name, @Location)";

                    var parameters = GarbageDynamicParameters.Create(name, location);

                    foreach (var param in parameters)
                    {
                        command.Parameters.Add(param);
                    }

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}