namespace MedExchange.Common.Enums
{
    public enum NotificationReason
    {
        PracticeVerified = 1,
        PracticeDeclined = 2,
        PracticeEnabled = 3,
        PracticeDisabled = 4,
        OrderCancellation = 5,
        JoinRequestApproval = 6,
        JoinRequestDenial = 7,
        InboundOrders = 8,
        ScheduledOrders = 9,
        AssignNewOrders = 10,
        PendingOrdersReminder = 11,
        SetupNewPractice = 12,
        ValidationRequests = 13,
        InactivePractices = 14,
        FinalizedOrders = 15,
        ProviderVerified = 16,
        ProviderDeclined = 17,
        InboundOrderMessage = 18,
        OrderPaymentStatusUpdated = 19,
    }
}