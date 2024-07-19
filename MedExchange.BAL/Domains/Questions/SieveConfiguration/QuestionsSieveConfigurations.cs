public class QuestionsSieveConfigurations : ISieveConfiguration
{
    public void Configure(SievePropertyMapper mapper)
    {
        mapper.Property<Questions>(e => e.QuestionBody)
              .CanFilter()
              .CanSort();
        mapper.Property<Questions>(e => e.UpdatedAt)
             .CanFilter()
             .CanSort();
        mapper.Property<Questions>(e => e.IsEnabled)
             .CanFilter()
             .CanSort();
    }
}