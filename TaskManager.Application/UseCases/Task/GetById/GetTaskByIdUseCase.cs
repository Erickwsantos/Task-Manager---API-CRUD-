using TaskManager.Comunication.Responses;

namespace TaskManager.Application.UseCases.Task.GetById;

public class GetTaskByIdUseCase
{
    public ResponseTask Execute(int id)
    {
        return new ResponseTask
        {
            Id = id,
            Nome = "Sample Task",
            Descricao = "This is a sample task description.",
            Prioridade = Comunication.Enums.Priority.Media,
            PrazoMaximo = DateTime.UtcNow.AddDays(5),
            Status = Comunication.Enums.Status.EmAndamento,

        };
    }
}