public record NotesForReadDto : BaseDto
{
    /// <summary>
    /// Gets or sets the id of the note.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Gets or sets the body of the note.
    /// </summary>
    public string NoteBody { get; set; }
    /// <summary>
    /// Gets or sets the user id who sent the note.
    /// </summary>
    public string SendBy { get; set; }
    /// <summary>
    /// Gets or sets the createdAt datetime of the note.
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}