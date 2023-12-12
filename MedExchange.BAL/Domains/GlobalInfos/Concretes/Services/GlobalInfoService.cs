namespace MedExchange.BAL.Domains.GlobalInfos.Concretes.Services
{
    public class GlobalInfoService: IGlobalInfoService
    {
        private readonly IGlobalInfoUnitOfWork _unitOfWork;
        private readonly IAddressesUnitOfWork _addressesUnitOfWork;

        public GlobalInfoService(IGlobalInfoUnitOfWork unitOfWork, IAddressesUnitOfWork addressesUnitOfWork)
        {
            _unitOfWork = unitOfWork;
            _addressesUnitOfWork = addressesUnitOfWork;
        }

        public async Task<GlobalInfoReadDto> GetGlobalInfoDetails()
        {
            var globalInfo = await _unitOfWork.GetGlobalInfoDetails();

            var globalInfoReadDto = globalInfo.Adapt<GlobalInfoReadDto>();

            globalInfoReadDto.MedExchangeCorporateAddress = globalInfo.MedExchangeCorporateAddress.Adapt<AddressesForReadDto>();

            return globalInfoReadDto;
        }

        
        public async Task<GlobalInfoReadDto> UpdateGlobalInfo(GlobalInfoUpdateDto dto)
        {
            var globalInfo = await _unitOfWork.GetGlobalInfoDetails();

            dto.MedExchangeCorporateAddress.Adapt(globalInfo.MedExchangeCorporateAddress);
            var updatedAddress = await _addressesUnitOfWork.UpdateAsync(globalInfo.MedExchangeCorporateAddress);

            dto.Adapt(globalInfo);
            updatedAddress.Adapt(globalInfo.MedExchangeCorporateAddress);

            var updatedGlobalInfo = await _unitOfWork.UpdateAsync(globalInfo);

            var globalInfoReadDto = updatedGlobalInfo.Adapt<GlobalInfoReadDto>();

            globalInfoReadDto.MedExchangeCorporateAddress = updatedGlobalInfo.MedExchangeCorporateAddress.Adapt<AddressesForReadDto>();

            return globalInfoReadDto;
        }

    }
}
