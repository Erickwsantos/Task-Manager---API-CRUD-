using TaskManager.Comunication.Requests;
using TaskManager.Comunication.Responses;

namespace TaskManager.Application.UseCases.Task.Create;

public class CreateTaskUseCase
{
    public ResponseCreateTask Execute(RequestTask request)
    {
        return new ResponseCreateTask
        {
            Id = 1,
            Nome = request.Nome,
            Descricao = request.Descricao,
            Prioridade = request.Prioridade,
            PrazoMaximo = request.PrazoMaximo,
            Status = request.Status
        };
    }
}