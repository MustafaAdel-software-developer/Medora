namespace MedExchange.BAL.Domains.Service.Dtos;
public class Service
{
    public string Name { get; set; }
    public string Description { get; set; }
    public List<Condition> Conditions { get; set; }
    public string Action { get; set; }
    public string UnitNumber { get; set; }
    public List<BillableItem> BillableItems { get; set; }
    public List<Guid> Locations { get; set; }
}
