using System.Collections.Generic;
using ServiceLayer.Models;

namespace PresentationLayer.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PrimaryRole { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public bool IsLecturer { get; set; }
        public bool CanCreateSubject { get; set; }
        public SubscriptionStatusDto? Subscription { get; set; }
        public OrganizationDashboardDto? Dashboard { get; set; }
        public IEnumerable<SubjectUsageDto> SubjectUsage { get; set; } = new List<SubjectUsageDto>();
        public IEnumerable<SubjectDto> Subjects { get; set; } = new List<SubjectDto>();
    }
}
