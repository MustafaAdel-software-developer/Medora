namespace MedExchange.PL.Controllers;

[Route("[controller]")]
[ApiController]
public class BankAccountInfosController : BaseController<BankAccountInfos, BankAccountInfosForCreateDto,
    BankAccountInfosForReadDto, BankAccountInfosForUpdateDto>
{
    private readonly IBankAccountInfosService _bankAccountInfosService;
    private readonly IBankAccountInfosUnitOfWork _bankAccountInfosUnitOfWork;
    private readonly IGenericService _genericService;

    public BankAccountInfosController(IBankAccountInfosUnitOfWork bankAccountInfosUnitOfWork,
            ILogger<BaseController<BankAccountInfos, BankAccountInfosForCreateDto,
                BankAccountInfosForReadDto, BankAccountInfosForUpdateDto>> logger,
            ISieveProcessor sieveProcessor,
            IBankAccountInfosService bankAccountInfosService,
            IGenericService genericService) : base(bankAccountInfosUnitOfWork, logger, genericService, sieveProcessor)
    {
        _bankAccountInfosService = bankAccountInfosService;
        _bankAccountInfosUnitOfWork = bankAccountInfosUnitOfWork;
        _genericService = genericService;
    }

    /// <summary>
    /// Retrieves a collection of bank account infos.
    /// </summary>
    /// <returns>
    /// Returns an HTTP 200 OK response containing a collection of bank account infos if the operation is successful.
    /// </returns>
    [NonAction]
    public override Task<IActionResult> Get(SieveModel sieveModel)
    {
        return base.Get(sieveModel);
    }

    [HttpGet("GetBankAccounts/{entityId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [AuthorizeAdminEntityData]
    public async Task<IActionResult> GetBankAccounts(Guid entityId, [FromQuery] SieveModel sieveModel)
    {
        var result = await _bankAccountInfosService.GetBankAccounts(entityId, sieveModel);
        return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
    }

    /// <summary>
    /// Retrieves the bank account infos with the specified ID.
    /// </summary>
    /// <param name="id">The unique identifier of the bank account infos.</param>
    /// <returns>
    /// Returns an HTTP 200 OK response containing the bank account infos if found.
    /// Returns an HTTP 404 Not Found response if the bank account infos with the specified ID is not found.
    /// </returns>
    [Authorize(Roles = "Admin"), AuthorizeBankAccountData]
    public override Task<IActionResult> Get(Guid id)
    {
        return base.Get(id);
    }

    /// <summary>
    /// Deletes the bank account infos with the specified ID.
    /// </summary>
    /// <param name="id">The unique identifier of the bank account infos to delete.</param>
    /// <returns>
    /// Returns an HTTP 200 OK response if the bank account infos is successfully deleted.
    /// Returns an HTTP 404 Not Found response if the bank account infos with the specified ID is not found.
    /// </returns>
    [Authorize(Roles = "Admin"), AuthorizeBankAccountData]
    public override async Task<IActionResult> Delete(Guid id)
    {
        var result = await _bankAccountInfosService.DeleteBankAccount(id);
        if (result is not null)
            return BadRequest(result);
        await base.Delete(id);
        return Ok(await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.BankAccount)));
    }

    /// <summary>
    /// Create an bank account infos.
    /// </summary>
    /// <param name="entityDto">The DTO representing the create bank account infos.</param>
    /// <returns>
    /// If the bank account infos is created successfully, an HTTP 200 OK response with the created bank account infos is returned.
    /// If the bank account infos dto is validation errors, an HTTP 400 Bad Request response with an appropriate validation message is returned.
    /// </returns>

    [Authorize(Roles = "Admin")]
    public override async Task<IActionResult> Post([FromBody] BankAccountInfosForCreateDto entityDto)
    {
        var result = await _bankAccountInfosService.AddBankAccount(entityDto);
        if (result is not null)
            return result.Status == ResponseMessages.UnAuthorized ? Forbid() : BadRequest(result);
        return Ok(await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Created(ResponseMessages.BankAccount)));
    }

    /// <summary>
    /// Updates an bank account infos by its ID.
    /// </summary>
    /// <param name="id">The ID of the bank account infos to update.</param>
    /// <param name="entityDto">The DTO representing the updated bank account infos.</param>
    /// <returns>
    /// If the bank account infos is updated successfully, an HTTP 200 OK response with the updated bank account infos is returned.
    /// If the bank account infos is not found, an HTTP 404 Not Found response with an appropriate error message is returned.
    /// </returns>
    [Authorize(Roles = "Admin"), AuthorizeBankAccountData]
    public override async Task<IActionResult> Put(Guid id, [FromBody] BankAccountInfosForUpdateDto entityDto)
    {
        var result = await _bankAccountInfosService.UpdateBankAccount(id, entityDto);
        if (result is not null) return BadRequest(result);
        return Ok(await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Updated(ResponseMessages.BankAccount)));
    }
}