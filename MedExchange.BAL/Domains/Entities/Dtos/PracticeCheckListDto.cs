namespace MedExchange.BAL.Domains.Entities.Dtos
{
    public record PracticeCheckListDto
    {
        public bool IndividualDataCompleted { get; set; }
        public bool ProviderDataCompleted { get; set; }
        public bool Location { get; set; }
        public bool DepositMethod { get; set; }
        public bool BillableItems { get; set; }
        public bool Service { get; set; }
        public bool IsServicePublished { get; set; }
        public bool PracticeApproval { get; set; }
        public bool VerifiedProvider { get; set; }
        public bool IsCurrentUserPhoneNumberVerified { get; set; }
    }
}
