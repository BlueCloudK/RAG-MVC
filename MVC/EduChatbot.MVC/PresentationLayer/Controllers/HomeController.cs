using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;
using PresentationLayer.Models.ViewModels;
using ServiceLayer.Services;

namespace PresentationLayer.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ISubjectService _subjectService;
    private readonly ICurrentUserService _currentUser;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IOrganizationService _organizationService;
    private readonly IAuditLogService _auditLogService;

    public HomeController(
        ISubjectService subjectService,
        ICurrentUserService currentUser,
        ISubscriptionService subscriptionService,
        IOrganizationService organizationService,
        IAuditLogService auditLogService)
    {
        _subjectService = subjectService;
        _currentUser = currentUser;
        _subscriptionService = subscriptionService;
        _organizationService = organizationService;
        _auditLogService = auditLogService;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        if (!_currentUser.IsAuthenticated)
            return View("Landing");

        var subjects = await _subjectService.GetAllAsync(includeDocuments: true);
        var user = await _currentUser.GetCurrentUserAsync();
        var isAdmin = await _currentUser.IsInRoleAsync(AuthConstants.Admin);
        var isLecturer = await _currentUser.IsInRoleAsync(AuthConstants.Lecturer);
        var isStudent = await _currentUser.IsInRoleAsync(AuthConstants.Student);
        var dashboard = await _organizationService.GetDashboardAsync();

        return View(new HomeIndexViewModel
        {
            DisplayName = string.IsNullOrWhiteSpace(user?.FullName) ? user?.Email ?? "User" : user.FullName,
            Email = user?.Email ?? string.Empty,
            PrimaryRole = isAdmin ? AuthConstants.Admin : isLecturer ? AuthConstants.Lecturer : isStudent ? AuthConstants.Student : "User",
            IsAdmin = isAdmin,
            IsLecturer = isLecturer,
            CanCreateSubject = dashboard.CanCreateSubject,
            Subscription = dashboard.Subscription,
            Dashboard = dashboard,
            SubjectUsage = await _auditLogService.GetSubjectUsageAsync(),
            Subjects = dashboard.Subjects.Any() ? dashboard.Subjects : subjects
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
