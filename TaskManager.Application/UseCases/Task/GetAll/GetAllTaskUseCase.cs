using TaskManager.Comunication.Responses;

namespace TaskManager.Application.UseCases.Task.GetAll;

public class GetAllTaskUseCase
{
    public ResponseAllTask Execute()
    {
        return new ResponseAllTask
        {
            Tasks = new List<ResponseShortTask>
            {
                new ResponseShortTask
                {
                    Id = 1, Nome = "Task 1", Descricao = "Description 1", Prioridade = Comunication.Enums.Priority.Alta,
                    PrazoMaximo = DateTime.Now.AddDays(5), Status = Comunication.Enums.Status.EmAndamento
                },
                new ResponseShortTask
                {
                    Id = 2, Nome = "Task 2", Descricao = "Description 2",
                    Prioridade = Comunication.Enums.Priority.Media, PrazoMaximo = DateTime.Now.AddDays(10),
                    Status = Comunication.Enums.Status.Aguardando
                },
                new ResponseShortTask
                {
                    Id = 3, Nome = "Task 3", Descricao = "Description 3",
                    Prioridade = Comunication.Enums.Priority.Baixa, PrazoMaximo = DateTime.Now.AddDays(15),
                    Status = Comunication.Enums.Status.Concluida
                }
            }
        };
    }
}