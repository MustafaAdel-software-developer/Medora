namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class ServiceCapabilitiesController : ControllerBase
    {
        private readonly IServiceCapabilitiesService _serviceCapabilitiesService;

        public ServiceCapabilitiesController(IServiceCapabilitiesService serviceCapabilitiesService)
        {
            _serviceCapabilitiesService = serviceCapabilitiesService;
        }

        [HttpPost("CreateServiceCapability")]
        public async Task<IActionResult> CreateServiceCapability(ServiceCapabilitiesForCreateDto dto)
        {
            var result = await _serviceCapabilitiesService.CreateCapabilityAsync(dto);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        [HttpGet("GetServiceCapabilityById/{id}")]
        public async Task<IActionResult> GetServiceCapabilityById(Guid id)
        {
            var result = await _serviceCapabilitiesService.GetServiceCapabilityByIdAsync(id);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("UpdateServiceCapability/{id}")]
        public async Task<IActionResult> UpdateServiceCapability(Guid id, ServiceCapabilitiesForUpdateDto dto)
        {
            var result = await _serviceCapabilitiesService.UpdateServiceCapabilityAsync(id, dto);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("DeleteServiceCapability/{id}")]
        public async Task<IActionResult> DeleteServiceCapability(Guid id)
        {
            var result = await _serviceCapabilitiesService.DeleteServiceCapabilityAsync(id);
            return result.Status == ResponseMessages.Success ? Ok(result) : result.Status == ResponseMessages.UnAuthorized ? Forbid() : NotFound(result);
        }

        [HttpGet("GetAllServiceCapabilities")]
        public async Task<IActionResult> GetAllServiceCapabilities()
        {
            var result = await _serviceCapabilitiesService.GetAllServiceCapabilitiesAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("ToggleEnable/{id}")]
        public async Task<IActionResult> ToggleEnable(Guid id)
        {
            var result = await _serviceCapabilitiesService.UpdateEnableOfServiceCapability(id);
            return result.Status == ResponseMessages.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("GetAssociatedServices/{id}")]
        public async Task<IActionResult> GetAssociatedServices(Guid id)
        {
            var result = await _serviceCapabilitiesService.GetAssociatedServicesAsync(id);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [HttpGet("GetAssociatedLocations/{id}")]
        public async Task<IActionResult> GetAssociatedLocations(Guid id)
        {
            var result = await _serviceCapabilitiesService.GetAssociatedLocationsAsync(id);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }

        [HttpPut("AssociateCapabilitiesToLocation/{locationId}")]
        public async Task<IActionResult> AssociateCapabilitiesWithLocation(
            Guid locationId,
            [FromBody] List<Guid> dto)
        {
            var result = await _serviceCapabilitiesService.AssociateCapabilitiesWithLocationAsync(locationId, dto);

            if (result.Status == ResponseMessages.Success)
                return Ok(result);
            else
                return BadRequest(result);
        }
    }
}
