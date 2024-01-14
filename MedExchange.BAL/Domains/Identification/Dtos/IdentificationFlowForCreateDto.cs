namespace MedExchange.BAL.Domains.Identification.Dtos
{
    /// <summary>
    /// Data transfer object (DTO) for creating an identification flow.
    /// </summary>
    public record IdentificationFlowForCreateDto
    {
        /// <summary>
        /// Gets or sets the data for creating an entity.
        /// </summary>
        public EntityForCreateDto Entity { get; set; }

        /// <summary>
        /// Gets or sets the data for creating an identification record.
        /// </summary>
        public IdentificationForCreateDto Identification { get; set; }

        /// <summary>
        /// Gets or sets the data for creating an entity principal address.
        /// </summary>
        public AddressesForCreateDto EntityPrincipalAddress { get; set; }

        /// <summary>
        /// Gets or sets the data for creating a registered agent address (nullable).
        /// </summary>
        public AddressesForCreateDto? RegisteredAgentAddress { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the application user associated with the identification flow.
        /// </summary>
        public string ApplicationUserId { get; set; }
    }
}