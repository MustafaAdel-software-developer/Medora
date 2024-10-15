public record NotesForCreateDto : BaseDto
{
    /// <summary>
    /// Gets or sets the body of the note.
    /// </summary>
    public string NoteBody { get; set; }
    /// <summary>
    /// Gets or sets the body of the note.
    /// </summary>
    public bool isOrderingMode { get; set; }
    /// <summary>
    /// Gets or sets the user id who sent the note.
    /// </summary>
    [JsonIgnore]
    public string SendBy { get; set; }
}