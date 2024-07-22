namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class QuestionsController : BaseController<Questions, QuestionsForCreateDto, QuestionsForReadDto, QuestionsForUpdateDto>
    {
        private readonly IQuestionsUnitOfWork _unitOfWork;
        private readonly IQuestionsServices _questionsServices;
        private readonly ICurrentUser _currentUser;
        public QuestionsController(ILogger<BaseController<Questions, QuestionsForCreateDto, QuestionsForReadDto, QuestionsForUpdateDto>> logger,
             ISieveProcessor sieveProcessor, IGenericService genericService, IQuestionsUnitOfWork unitOfWork
, IQuestionsServices questionsServices, ICurrentUser currentUser) : base(unitOfWork, logger, genericService, sieveProcessor)
        {
            _unitOfWork= unitOfWork;
            _questionsServices = questionsServices;
            _currentUser = currentUser;
        }

        #region non Action
        [NonAction]
        public override Task<IActionResult> Get(SieveModel sieveModel)
        {
            return base.Get(sieveModel);
        }

        [NonAction]
        public override Task<IActionResult> Post([FromBody] QuestionsForCreateDto dto)
        {
            return base.Post(dto);
        }
        [NonAction]
        public override Task<IActionResult> Put(Guid id, [FromBody] QuestionsForUpdateDto dto)
        {
            return base.Put(id, dto);
        }
        #endregion

        /// <summary>
        /// Retrieves all questions for a specific entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to retrieve questions for.</param>
        /// <param name="sieveModel">The SieveModel for pagination and filtering.</param>
        /// <returns>
        /// 200 OK with the list of questions if successful.
        /// 400 Bad Request if there was an issue retrieving the questions, along with the error message.
        /// </returns>
        [HttpGet("GetAllQuestions/{entityId}"),AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllQuestions(Guid entityId, [FromQuery] SieveModel sieveModel)
        {
            var result = await _questionsServices.GetAllQuestionsByEntityId(entityId, sieveModel);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }
        /// <summary>
        /// Retrieves an item by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the item to retrieve.</param>
        /// <returns>The item with the specified ID.</returns>
        public override async Task<IActionResult> Get(Guid id)
        {
            var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return Forbid();
            return await base.Get(id);
        }
        /// <summary>
        /// Adds a new question to the specified entity.
        /// </summary>
        /// <param name="entityId">The ID of the entity to add the question to.</param>
        /// <param name="dto">The QuestionsForCreateDto containing the details of the question to add.</param>
        /// <returns>
        /// 200 OK if the question is added successfully, along with the new question details.
        /// 400 Bad Request if there was an issue adding the question, along with the error message.
        /// </returns>
        [HttpPost("AddQuestion/{entityId}"), AuthorizeAdminEntityData]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddQuestion(Guid entityId, QuestionsForCreateDto dto)
        {
            var result = await _questionsServices.AddQuestion(entityId, dto);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }
        /// <summary>
        /// Edits a question with the specified ID.
        /// </summary>
        /// <param name="QuestionId">The ID of the question to edit.</param>
        /// <param name="dto">The QuestionsForUpdateDto containing the updated question details.</param>
        /// <returns>
        /// 200 OK if the question is edited successfully, along with the updated question details.
        /// 404 Not Found if the question with the specified ID is not found.
        /// </returns>
        [HttpPut("EditQuestion/{QuestionId}"),Authorize(Roles="Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EditQuestion(Guid QuestionId, QuestionsForUpdateDto dto)
        {
            var result = await _questionsServices.EditQuestion(QuestionId, dto);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return NotFound(result.AsT1);
        }
        /// <summary>
        /// Deletes an item with the specified ID.
        /// </summary>
        /// <param name="id">The ID of the item to delete.</param>
        /// <returns>The result of the delete operation.</returns>
        [Authorize(Roles= "Admin")]
        public override async Task<IActionResult> Delete(Guid id)
        {
            var entityIdSecurityCheck = await _unitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (entityIdSecurityCheck != Guid.Parse(_currentUser.GetEntityId()))
                return Forbid();
            return await base.Delete(id);
        }
        /// <summary>
        /// Deletes multiple questions based on their IDs.
        /// </summary>
        /// <param name="questionIds">The list of question IDs to delete.</param>
        /// <returns>
        /// 200 OK if the questions are deleted successfully.
        /// 400 Bad Request if there was an issue deleting the questions, along with the error message.
        /// </returns>
        [HttpDelete("DeleteSelectedQuestions"), Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteSelectedQuestions(List<Guid> questionIds)
        {
            var result = await _questionsServices.DeleteSelectedQuestions(questionIds);
            if (result.IsT0)
                return Ok(result.AsT0);
            if (result.AsT1.Status == ResponseMessages.UnAuthorized)
                return Forbid();
            return BadRequest(result.AsT1);
        }

    }
}
