namespace Medora.BAL.Domains.GlobalInfos.Concretes.Services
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

            globalInfoReadDto.MedoraCorporateAddress = globalInfo.MedoraCorporateAddress.Adapt<AddressesForReadDto>();

            return globalInfoReadDto;
        }

        
        public async Task<GlobalInfoReadDto> UpdateGlobalInfo(GlobalInfoUpdateDto dto)
        {
            var globalInfo = await _unitOfWork.GetGlobalInfoDetails();

            dto.MedoraCorporateAddress.Adapt(globalInfo.MedoraCorporateAddress);
            var updatedAddress = await _addressesUnitOfWork.UpdateAsync(globalInfo.MedoraCorporateAddress);

            dto.Adapt(globalInfo);
            updatedAddress.Adapt(globalInfo.MedoraCorporateAddress);

            var updatedGlobalInfo = await _unitOfWork.UpdateAsync(globalInfo);

            var globalInfoReadDto = updatedGlobalInfo.Adapt<GlobalInfoReadDto>();

            globalInfoReadDto.MedoraCorporateAddress = updatedGlobalInfo.MedoraCorporateAddress.Adapt<AddressesForReadDto>();

            return globalInfoReadDto;
        }

    }
}
