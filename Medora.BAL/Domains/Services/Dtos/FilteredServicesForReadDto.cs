public record FilteredServicesForReadDto
{
    public List<ServicesForReadDto> ServicesForRead { get; set; }
    public int Count { get; set; }
}