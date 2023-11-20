namespace MedExchange.BAL.Domains.CptCode.Concretes.Services;

public class CptCodesService : ICptCodesService
{
    private readonly ICptCodesUnitOfWork _cptCodesUnitOfWork;
    private readonly ISieveProcessor _sieveProcessor;

    public CptCodesService(ICptCodesUnitOfWork cptCodesUnitOfWork, ISieveProcessor sieveProcessor)
    {
        _cptCodesUnitOfWork = cptCodesUnitOfWork;
        _sieveProcessor = sieveProcessor;
    }

    public async Task<List<CptCodesForReadDto>> GetCptCodes(SieveModel sieveModel)
    {
        var filterString = sieveModel.Filters;
        if (sieveModel.Filters is not null)
        {
            var searchTerms = sieveModel.Filters.Split(' ');
            var filterBuilder = new StringBuilder();

            foreach (var term in searchTerms)
            {
                filterBuilder.Append($"(FriendlyShort|CPTCode)@=*{term},");
            }

            sieveModel.Filters = filterBuilder.ToString().TrimEnd(',');
        }

        var cptCodesDtos = await _cptCodesUnitOfWork.GetCptCodes(sieveModel, filterString);

        if (cptCodesDtos.Count == 0 && sieveModel.Filters is not null)
        {
            sieveModel.Filters = filterString;
            var searchTerms = sieveModel.Filters.Split(' ');
            var filterBuilder = new StringBuilder();

            foreach (var term in searchTerms)
            {
                filterBuilder.Append($"(FriendlyFull|Description)@=*{term},");
            }

            sieveModel.Filters = filterBuilder.ToString().TrimEnd(',');
            cptCodesDtos = await _cptCodesUnitOfWork.GetCptCodes(sieveModel, filterString);
        }
        var filtredModel = new SieveModel();
        filtredModel.Filters = sieveModel.Filters;
        if (cptCodesDtos.Count > 0)
        {
            var count = await _cptCodesUnitOfWork.GetCountForFilterQuery(filtredModel, _sieveProcessor);
            cptCodesDtos[0].Count = count;
        }

        return cptCodesDtos;
    }
}