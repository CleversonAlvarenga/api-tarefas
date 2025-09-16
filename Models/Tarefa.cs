namespace Api_Tarefas.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public required string Descricao { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime DataFechamento { get; set; }
        public string Status { get; set; } = "Aberta";
    }
}
