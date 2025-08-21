using TaskManager.Comunication.Enums;

namespace TaskManager.Comunication.Responses;

public class ResponseTask
{
    public int Id { get; set; }
    
    public string Nome { get; set; } = string.Empty;
    
    public string Descricao { get; set; } = string.Empty;
    
    public Priority Prioridade { get; set; }
    
    public DateTime PrazoMaximo { get; set; }
    
    public Status Status { get; set; }
}