public record FiltersForReadDto
{
    public string SearchState { get; set; }
    public List<string> CategoriesKeys { get; set; }
    public bool MyServicesOnly { get; set; }
    public bool IsSavedService { get; set; } = false;
}