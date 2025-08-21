using TaskManager.Comunication.Enums;

namespace TaskManager.Comunication.Requests;

public class RequestTask
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public Priority Prioridade { get; set; }
    public DateTime PrazoMaximo { get; set; }
    public Status Status { get; set; }
}