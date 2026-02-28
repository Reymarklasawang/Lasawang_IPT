using GarbageBinWPF.Domain.Models;

namespace GarbageBinWPF.Domain.Commands
{
    public interface IUpdateGarbageCommands
    {
        void Execute(GarbageModels garbage);
    }
}