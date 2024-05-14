namespace MedExchange.BAL.Domains.Service.Dtos;
public class RootObject
{
    public GeneralInfo GeneralInfo { get; set; }
    public List<Service> Services { get; set; }
    public List<Question> Questions { get; set; }
}
