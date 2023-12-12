namespace MedExchange.BAL.Domains.GlobalInfos.Contracts.UnitOfWorks
{
    public interface IGlobalInfoUnitOfWork : IBaseUnitOfWork<GlobalInfo>
    {
        Task<GlobalInfo> GetGlobalInfoDetails();
    }
}