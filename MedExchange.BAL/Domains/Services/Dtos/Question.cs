namespace MedExchange.BAL.Domains.Service.Dtos;
public class Question
{
    public string Type { get; set; }
    public string Label { get; set; }
    public List<Option> Options { get; set; }
    public Conditions Conditions { get; set; }
    public int Order { get; set; }
    public bool Required { get; set; }
}
