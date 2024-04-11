namespace MedExchange.BAL.Domains.EntityUserPreferences.Dtos
{
    public record UserPreferencesForReadDto : BaseDto
    {
        public DashboardView LastDashboardView { get; set; } = DashboardView.Rendering;
        public bool IsDefaultPractice { get; set; } = false;
        public bool IsBannerRead { get; set; } = false;
        public bool IsCheckListClosed { get; set; }

    }
}
