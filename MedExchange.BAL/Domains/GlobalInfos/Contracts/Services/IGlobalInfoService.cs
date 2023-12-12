namespace MedExchange.BAL.Domains.GlobalInfos.Contracts.Services
{
    public interface IGlobalInfoService
    {
        Task<GlobalInfoReadDto> GetGlobalInfoDetails();
        Task<GlobalInfoReadDto> UpdateGlobalInfo(GlobalInfoUpdateDto dto);
    }
}
