namespace MedExchange.BAL.Domains.Service.Dtos;
public class GeneralInfo
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Guid> Locations { get; set; }
    public List<BillableItem> Billables { get; set; }
}
