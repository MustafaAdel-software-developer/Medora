namespace MedExchange.Common.Helpers
{
    public static class Routes
    {
        public static string RegistrationPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}registration";

        public static string CompleteRegistrationPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}completeRegistration";

        public static string VerifySuccessPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}verifySuccess";

        public static string ResetPasswordPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}resetPassword";

        public static string ResetAdminPasswordPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}admin/resetPassword";

        public static string LoginPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}login";

        public static string SystemAdminLoginPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}admin/login";

        public static string DashboardPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}Dashboard";

        public static string ViewInvitation(IWebHostEnvironment env) => $"{GetClientUrl(env)}viewInvitation";

        public static string NotFound(IWebHostEnvironment env) => $"{GetClientUrl(env)}NotFound";

        public static string ViewSystemAdminInvitation(IWebHostEnvironment env) => $"{GetClientUrl(env)}admin/ViewInvitation";

        public static string SystemAdminRegistrationPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}admin/registration";

        public static string PaymentSuccessPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}PaymentSuccess";

        public static string AcceptOrderPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}order-accepted";

        public static string DeniedOrderPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}order-denied";

        public static string AlreadyAcceptOrderPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}order-already-Accepted";

        public static string AlreadyDeniedOrderPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}order-already-denied";

        public static string OrderConfirmation(IWebHostEnvironment env) => $"{GetClientUrl(env)}order-confirmation";

        public static string ExpiredLink(IWebHostEnvironment env) => $"{GetClientUrl(env)}expired-link";

        public static string InvalidLink(IWebHostEnvironment env) => $"{GetClientUrl(env)}invalid-link";

        public static string AlreadyCompleteProviderDataPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}verified-success";

        public static string CheckOut(IWebHostEnvironment env) => $"{GetClientUrl(env)}checkout";

        public static string CompleteProviderDataPage(IWebHostEnvironment env) => $"{GetClientUrl(env)}complete-provider-data";

        public static string DownloadOrderDocuments(IWebHostEnvironment env) => $"{GetClientUrl(env)}Orders/PatientDownloadOrderDocuments";

        public static string DownloadOrderDocument(IWebHostEnvironment env) => $"{GetClientUrl(env)}EntityDocuments/DownloadDocumentById";

        public static string CaptureViaMobile(IWebHostEnvironment env) => $"{GetClientUrl(env)}captureViaMobile";

        public static string CheckOutReturn(IWebHostEnvironment env) => $"{GetClientUrl(env)}return?session-id=" + "{CHECKOUT_SESSION_ID}";

        public static string GetHostUrl()
        {
            var serviceProvider = new ServiceCollection()
                .AddHttpContextAccessor()
                .BuildServiceProvider();

            var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
            var request = httpContextAccessor.HttpContext.Request;
            var host = $"{request.Scheme}://{request.Host}";
            return $"{host}/";
        }

        public static string GetClientUrl(IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
                return "https://localhost:44413/";
            return GetHostUrl();
        }
    }
}