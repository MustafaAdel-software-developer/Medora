    public class DiagnosisSieveConfiguration : ISieveConfiguration
    {
        public void Configure(SievePropertyMapper mapper)
        {
            mapper.Property<Diagnosis>(p => p.Name)
                  .CanFilter()
                  .CanSort();

            mapper.Property<Diagnosis>(p => p.Description)
                  .CanFilter()
                  .CanSort();

            mapper.Property<DiagnosisForReadDto>(p => p.Name)
                  .CanFilter()
                  .CanSort();

            mapper.Property<DiagnosisForReadDto>(p => p.Description)
              .CanFilter()
              .CanSort();
    }
    }
