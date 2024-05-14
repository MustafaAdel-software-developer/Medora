public record FindServicesForReadDto
{
    public List<ServicesForReadDto> Services { get; set; }
    public int Count { get; set; }
}