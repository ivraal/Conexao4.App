using CommunityToolkit.Mvvm.Input;
using Conexao4.App.Models;

namespace Conexao4.App.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}