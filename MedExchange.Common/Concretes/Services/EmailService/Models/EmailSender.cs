public class EmailSender
{
    public List<MailboxAddress> To { get; set; }
    public string Subject { get; set; }
    public string Content { get; set; }
    public string NameOfVariable { get; set; }
    public string From { get; set; }
    public string Name { get; set; }
    public List<Attachment> Attachments { get; set; }

    public EmailSender(IEnumerable<string> to, string subject, string content, string nameOfVariable, string from = null, string name = null)
    {
        To = new List<MailboxAddress>();
        To.AddRange(to.Select(x => new MailboxAddress("email", x)));
        Subject = subject;
        Content = content;
        NameOfVariable = nameOfVariable;
        From = from;
        Name = name;
        Attachments = new List<Attachment>();
    }
}