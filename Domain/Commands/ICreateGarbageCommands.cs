using GarbageBinWPF.Domain.Models;

namespace GarbageBinWPF.Domain.Commands
{
    public interface ICreateGarbageCommand
    {
        void Execute(GarbageModels garbage);
    }
}