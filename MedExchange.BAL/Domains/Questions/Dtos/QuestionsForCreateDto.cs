/// <summary>
/// Data transfer object for creating a question.
/// </summary>
public record QuestionsForCreateDto :BaseDto
{
    /// <summary>
    /// Gets or sets the question text.
    /// </summary>
    public string Question { get; set; }
}
