/// <summary>
/// Data transfer object for updating a question.
/// </summary>
public record QuestionsForUpdateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the updated question text.
    /// </summary>
    public string Question { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the question is enabled.
    /// </summary>
    public bool IsEnabled { get; set; } = true;
}
