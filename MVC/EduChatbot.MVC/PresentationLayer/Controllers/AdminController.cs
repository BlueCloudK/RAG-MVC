using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Models;
using ServiceLayer.Services;

namespace PresentationLayer.Controllers;

[Authorize(Roles = AuthConstants.Admin)]
public class AdminController : Controller
{
    private readonly IAdminService _adminService;
    private readonly IAuditLogService _auditLogService;

    public AdminController(IAdminService adminService, IAuditLogService auditLogService)
    {
        _adminService = adminService;
        _auditLogService = auditLogService;
    }

    public IActionResult Index()
    {
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Users()
    {
        return View(await _adminService.GetUsersAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(AdminCreateUserInput input)
    {
        var result = await _adminService.CreateUserAsync(input);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUser(AdminEditUserInput input)
    {
        await _adminService.UpdateUserAsync(input);
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> Memberships()
    {
        return View(await _adminService.GetMembershipsAsync());
    }

    public async Task<IActionResult> Activity()
    {
        return View(new AuditDashboardDto
        {
            RecentLogs = await _auditLogService.GetRecentLogsAsync(),
            SubjectUsage = await _auditLogService.GetSubjectUsageAsync()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMembership(AdminMembershipInput input)
    {
        await _adminService.AddMembershipAsync(input);
        return RedirectToAction(nameof(Memberships));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMembership(int membershipId)
    {
        await _adminService.RemoveMembershipAsync(membershipId);
        return RedirectToAction(nameof(Memberships));
    }
}
