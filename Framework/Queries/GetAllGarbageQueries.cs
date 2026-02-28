namespace GarbageBinWPF.Framework.Queries
{
    public static class GetAllGarbageQueries
    {
        public static string GetAll()
        {
            return "SELECT Id, Name, Location FROM Garbage";
        }
    }
}