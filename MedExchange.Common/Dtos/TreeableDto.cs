namespace MedExchange.Common.Dtos
{
    public record TreeableDto<T> : BaseDto
    {
        public string Key { get; set; }

        public string? ParentId { get; set; }
        public List<T> Children { get; set; }
    }
}
