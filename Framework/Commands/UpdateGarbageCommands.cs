using GarbageBinWPF.Framework.Parameters;

namespace GarbageBinWPF.Framework.Commands
{
    public class UpdateGarbageCommands
    {
        private readonly Repository _repository;

        public UpdateGarbageCommands()
        {
            _repository = new Repository();
        }

        public void Execute(int id, string name, string location)
        {
            using (var connection = _repository.CreateConnection())
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Garbage SET Name=@Name, Location=@Location WHERE Id=@Id";

                // Create and add the Id parameter using IDbCommand/IDbDataParameter API (works for IDbCommand)
                var idParam = command.CreateParameter();
                idParam.ParameterName = "@Id";
                idParam.Value = id;
                command.Parameters.Add(idParam);

                // Add returned SqlParameter instances one-by-one (IDataParameterCollection has Add(object) but not AddRange)
                foreach (var p in GarbageDynamicParameters.Create(name, location))
                {
                    command.Parameters.Add(p);
                }

                command.ExecuteNonQuery();
            }
        }
    }
}