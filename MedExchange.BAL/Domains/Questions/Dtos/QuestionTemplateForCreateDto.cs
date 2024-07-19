namespace MedExchange.BAL.Domains.Question.Dtos
{
    public class QuestionTemplateForCreateDto
    {
        public string Type { get; set; }
        public string Label { get; set; }
        public List<Option> Options { get; set; }
    }
}
