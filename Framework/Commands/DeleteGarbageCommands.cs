using GarbageBinWPF.Framework.Parameters;

namespace GarbageBinWPF.Framework.Commands
{
    public class DeleteGarbageCommands
    {
        private readonly Repository _repository;

        public DeleteGarbageCommands()
        {
            _repository = new Repository();
        }

        public void Execute(int id)
        {
            using (var connection = _repository.CreateConnection())
            {
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Garbage WHERE Id=@Id";
                command.Parameters.Add(GarbageDynamicParameters.WithId(id));

                command.ExecuteNonQuery();
            }
        }
    }
}