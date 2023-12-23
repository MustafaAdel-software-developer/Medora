namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record EntityForDetailedUpdateDto : BaseDto
    {
        public EntityForDetailedUpdateDto()
        {
            EntityImageFile = new FileUploadDto();
        }
        /// <summary>
        /// Gets or sets the Name of the entity.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Gets or sets the EntityPrincipalAddress of the entity.
        /// </summary>
        public AddressesForUpdateDto EntityPrincipalAddress { get; set; }
        /// <summary>
        /// Gets or sets the DoingBusinessAsName of the entity.
        /// </summary>
        public string? DoingBusinessAsName { get; set; }
        /// <summary>
        /// Gets or sets the RegisteredAgentAddress of the entity.
        /// </summary>
        public AddressesForUpdateDto? RegisteredAgentAddress { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportName of the entity.
        /// </summary>
        public string? TechnicalSupportName { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportPhoneNumber of the entity.
        /// </summary>
        public string? TechnicalSupportPhoneNumber { get; set; }
        /// <summary>
        /// Gets or sets the TechnicalSupportEmail of the entity.
        /// </summary>
        public string? TechnicalSupportEmail { get; set; }
        /// <summary>
        /// Gets or sets the Description of the entity.
        /// </summary>
        public string? Description { get; set; }
        /// <summary>
        /// Gets or sets the file upload information for the entity image associated with the identification.
        /// </summary>
        public FileUploadDto? EntityImageFile { get; set; }
        /// <summary>
        /// Gets or sets the Type of the entity.
        /// </summary>
        public EntityType EntityType { get; set; }
    }
}