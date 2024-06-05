namespace MedExchange.BAL.Domains.ServiceCapabilities.Contracts.Services
{
    public interface IServiceCapabilitiesService
    {
        Task<OneOf<ServiceCapabilitiesForReadDto, Response>> CreateCapabilityAsync(ServiceCapabilitiesForCreateDto dto);
        Task<OneOf<ServiceCapabilitiesForReadDto, Response>> GetServiceCapabilityByIdAsync(Guid id);
        Task<OneOf<ServiceCapabilitiesForReadDto,Response>> UpdateServiceCapabilityAsync(Guid id, ServiceCapabilitiesForUpdateDto updateDto);
        Task<Response> DeleteServiceCapabilityAsync(Guid id);
        Task<List<ServiceCapabilitiesForReadDto>> GetAllServiceCapabilitiesAsync();
        Task<Response> UpdateEnableOfServiceCapability(Guid id);
        Task<OneOf<List<ServicesForReadDto>, Response>> GetAssociatedServicesAsync(Guid capabilityId);
        Task<OneOf<List<LocationForReadDto>, Response>> GetAssociatedLocationsAsync(Guid capabilityId);
        Task<Response> AssociateCapabilitiesWithLocationAsync(Guid locationId, List<Guid> dto);
    }
}
