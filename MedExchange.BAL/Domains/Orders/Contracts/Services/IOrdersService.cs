namespace MedExchange.BAL.Domains.Orders.Contracts.Services
{
    public interface IOrdersService
    {
        Task<OneOf<List<OrdersForReadDto>, Response>> GetOrders(Guid entityId, SieveModel sieveModel);

        Task<OneOf<Guid, Response>> CreateOrderAsync(Guid serviceId, OrdersForCreateDto ordersDto);

        Task<OneOf<List<BillableItemFeeCalculationDto>, Response>> BillableItemsFeeCalculation(CalculateBillableItemsFeeDto billableItemsDto);

        Task<OneOf<List<OrdersForReadDto>, Response>> GetOrderingPracticeOrders(Guid entityId, SieveModel sieveModel);

        Task<OneOf<FileDownloadDto, Response>> DownloadResultFileById(Guid id); 

        Task<OneOf<UploadFileResultDataForReadDto, Response>> GetOrderUploadedResultFiles(Guid orderId);

        Task<OneOf<FileDownloadDto, Response>> DownloadOrderCheckInPass(Guid orderId);

        Task<Response> DeleteResultUploadedFile(Guid orderResultId);

        Task<Response> DeleteOrder(Guid orderId);

        Task<OneOf<OrdersForReadDto, AuthResponse, Response>> UpdateOrderAsync(Guid orderId, OrdersForUpdateDto order, CancellationToken ct);

        Task<OneOf<int, Response>> AcceptOrDenyTheOrder(AcceptOrDenyOrderDto acceptOrDenyOrder);

        Task<OneOf<OrdersForReadDto, AuthResponse, Response>> ArchieveOrder(Guid orderId);

        Task<OneOf<OrdersForReadDto, Response>> UnArchieveOrder(Guid orderId);

        Task<OneOf<NotesForReadDto, AuthResponse, Response>> AddNoteToOrder(Guid orderId, NotesForCreateDto notesCreateDto);

        Task<OneOf<List<NotesForReadDto>, Response>> GetNotesByOrderId(Guid orderId);

        Task<OneOf<ZippedFileDownloadDto, Response>> DownloadOrderFilesByOrderId(Guid orderId, bool isResult);

        Task<Response> UpdateOrderOrderingProviderAsync(Guid orderId, OrderingOrderForUpdateDto orderDto, CancellationToken ct);

        Task<OneOf<int, Response>> GetHoldedOrdersCountByEntityId(Guid entityId);

        Task<OneOf<List<OrderNotificationsDto>, Response>> GetOrdersNotificationsByEntityId(Guid entityId);

        Task<OneOf<OrderDetails, Response>> GetOrderDetails(Guid orderId, DashboardView dashboardView);

        Task<OneOf<OrderBillableItemsDetailsForReadDto, Response>> GetOrderBillableItemsDetails(Guid orderId, DashboardView dashboardView);

        Task<OneOf<OrderScheduledDetailsForReadDto, Response>> GetOrderScheduledDetails(Guid orderId);

        Task<OneOf<string, Response>> GetPatientMrnRecord(Guid orderId);

        Task<OneOf<FileDownloadDto, Response>> DownloadOrderSummary(Guid orderId);

        Task<long> GetOrderNumber(Guid orderId);

        Task<OneOf<OrderSmsDataForReadDto, Response>> GetOrderData(Guid id);

        Task<Response> ResendProviderApproval(Guid orderId);

        Task<Response> ResendOrderReceiptToPatient(Guid orderId);

        Task<OneOf<FileDownloadDto, Response>> DownloadRendringRecieptSummary(Guid orderId);

        Task<OneOf<FileDownloadDto, Response>> DownloadPatientRecieptSummary(Guid orderId);

        Task<Response> CheckUserPinCode(CheckPinCodeDto checkPinCodeDto);

        Task<Response> CheckProviderPinCodeExistenceByOrderId(Guid orderId);
        Task<OneOf<FileDownloadDto, Response>> DownloadRemittanceAdviceDocumentByOrderNo(long orderNo);
    }
}