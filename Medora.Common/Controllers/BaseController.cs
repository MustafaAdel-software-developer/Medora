namespace Common.BaseController
{
    [Produces("application/json")]
    [Authorize]
    public class BaseController<TEntity, TForCreateDto, TForReadDto, TForUpdateDto> : ControllerBase
        where TEntity : BaseEntity
        where TForCreateDto : BaseDto
        where TForReadDto : BaseDto
        where TForUpdateDto : BaseDto
    {
        protected readonly IBaseUnitOfWork<TEntity> _unitOfWork;
        private readonly IGenericService _genericService;
        protected readonly ILogger<BaseController<TEntity, TForCreateDto, TForReadDto, TForUpdateDto>> _logger;
        private readonly ISieveProcessor _sieveProcessor;

        public BaseController(IBaseUnitOfWork<TEntity> unitOfWork,
            ILogger<BaseController<TEntity, TForCreateDto, TForReadDto, TForUpdateDto>> logger,
            IGenericService genericService,
            ISieveProcessor sieveProcessor)

        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _genericService = genericService;
            _sieveProcessor = sieveProcessor;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public virtual async Task<IActionResult> Get([FromQuery] SieveModel sieveModel)
        {
            var entities = _unitOfWork.ReadUntrackedEntities();
            entities = _sieveProcessor.Apply(sieveModel, entities);
            return Ok(entities.ToList().Adapt<List<TForReadDto>>());
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public virtual async Task<IActionResult> Get(Guid id)
        {
            TEntity entity = await _unitOfWork.ReadByIdAsync(id);
            if (entity is null) return NotFound(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name)));
            TForReadDto entityDto = entity.Adapt<TForReadDto>();
            return Ok(entityDto);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public virtual async Task<IActionResult> Post([FromBody] TForCreateDto entityDto)
        {
            await _genericService.ValidateDto(entityDto);
            var entity = entityDto.Adapt<TEntity>();
            entity = await _unitOfWork.CreateAsync(entity);
            var response = new
            {
                Message = ResponseMessages.Created(typeof(TEntity).Name),
                Entity = entity.Adapt<TForReadDto>()
            };
            return Ok(response);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public virtual async Task<IActionResult> Put(Guid id, [FromBody] TForUpdateDto entityDto)
        {
            await _genericService.ValidateDto(entityDto);
            var entity = await _unitOfWork.ReadByIdAsync(id);
            if (entity == null) return NotFound(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name)));
            entityDto.Adapt(entity);
            entity.Id = id;
            entity = await _unitOfWork.UpdateAsync(entity);
            var response = new
            {
                Message = ResponseMessages.Updated(typeof(TEntity).Name),
                Entity = entity.Adapt<TForReadDto>()
            };
            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public virtual async Task<IActionResult> Delete(Guid id)
        {
            TEntity entity = await _unitOfWork.ReadByIdAsync(id);
            if (entity is null) return NotFound(await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(typeof(TEntity).Name)));
            await _unitOfWork.DeleteAsync(id);
            return Ok(ResponseMessages.Deleted(typeof(TEntity).Name));
        }
    }
}