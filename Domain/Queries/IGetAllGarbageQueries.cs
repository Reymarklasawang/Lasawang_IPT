using System.Collections.Generic;
using GarbageBinWPF.Domain.Models;

namespace GarbageBinWPF.Domain.Queries
{
    public interface IGetAllGarbageQueries
    {
        IEnumerable<GarbageModels> Execute();
    }
}