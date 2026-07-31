public record QuestionsForReadDto : BaseDto
{
    public Guid Id { get; set; }
    public string Question { get; set; }
    public string QuestionBody { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsEnabled { get; set; }
    public int Count { get; set; }
}