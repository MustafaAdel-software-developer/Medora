namespace MedExchange.BAL.Domains.AssignTaxonomie.Concretes.Sevices
{
    public class AssignTaxonomyService : IAssignTaxonomyService
    {
        private readonly IAssignTaxonomiesUnitOfWork _assignTaxonomiesUnitOfWork;

        public AssignTaxonomyService(
            IAssignTaxonomiesUnitOfWork assignTaxonomiesUnitOfWork)
        {
            _assignTaxonomiesUnitOfWork = assignTaxonomiesUnitOfWork;
        }
    }
}