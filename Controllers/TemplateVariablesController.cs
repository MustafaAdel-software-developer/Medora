namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TemplateVariablesController : ControllerBase
    {
        private readonly ITemplateVariablesService _templateVariablesService;
        public TemplateVariablesController(ITemplateVariablesService templateVariablesService)
        {
            _templateVariablesService = templateVariablesService;
        }


        [HttpGet("GetAllVariables/{entityId}")]
        public async Task<IActionResult> GetAllVariablesAsync(Guid entityId)
        {
            var result = await _templateVariablesService.GetAllVariablesAsync(entityId);
            return result.IsT0? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        [HttpPost("AddVariable")]
        public async Task<IActionResult> AddAsync([FromBody] TemplateVariablesForCreateDto dto)
        {
            var result = await _templateVariablesService.AddVariableAsync(dto);
            return result.IsT0? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        [HttpPut("UpdateVariableById/{id}")]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] TemplateVariablesForUpdateDto dto)
        {
            var result = await _templateVariablesService.UpdateVariableAsync(id, dto);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        [HttpDelete("DeleteVariable/{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var result = await _templateVariablesService.DeleteVariableAsync(id);
            return result.Status == ResponseMessages.Success? Ok(result) : BadRequest(result);
        }
    }
}
