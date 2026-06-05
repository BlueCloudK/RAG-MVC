using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models.ViewModels;
using ServiceLayer.Services;


namespace PresentationLayer.Controllers
{
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IAccessControlService _accessControlService;

        public ChatController(IChatService chatService, IHttpClientFactory httpClientFactory, IAccessControlService accessControlService)
        {
            _chatService = chatService;
            _httpClientFactory = httpClientFactory;
            _accessControlService = accessControlService;
        }

        public async Task<IActionResult> Index(int? subjectId, int? sessionId, string? tab = null)
        {
            if (subjectId == null)
                return RedirectToAction("Index", "Home");

            var chatPage = await _chatService.GetChatPageAsync(subjectId.Value, sessionId);
            if (chatPage == null)
                return RedirectToAction("Index", "Home");

            return View(new ChatViewModel
            {
                CurrentSubject = chatPage.CurrentSubject,
                CurrentSession = chatPage.CurrentSession,
                ChatSessions = chatPage.ChatSessions,
                ActiveSessionId = chatPage.ActiveSessionId,
                CurrentDocuments = chatPage.CurrentDocuments,
                SubjectMembers = chatPage.SubjectMembers,
                AvailableSubjectMembers = chatPage.AvailableSubjectMembers,
                CanManageSubject = chatPage.CanManageSubject,
                CanUploadDocuments = chatPage.CanUploadDocuments,
                CanDeleteDocuments = chatPage.CanDeleteDocuments,
                CanDeleteSubject = await _accessControlService.IsAdminAsync(),
                ActiveTab = NormalizeTab(tab, chatPage.CanManageSubject)
            });
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(int subjectId, string content, int? sessionId)
        {
            var result = await _chatService.SendMessageAsync(subjectId, content, sessionId);

            if (!result.Success)
            {
                if (IsAjaxRequest())
                {
                    Response.StatusCode = result.StatusCode;
                    return Json(new { success = false, message = result.Message });
                }

                return RedirectToAction("Index", new { subjectId });
            }

            if (IsAjaxRequest())
            {
                return Json(new
                {
                    success = true,
                    sessionId = result.SessionId,
                    user = new
                    {
                        id = result.User?.Id,
                        content = result.User?.Content
                    },
                    bot = new
                    {
                        id = result.Bot?.Id,
                        content = result.Bot?.Content,
                        sourceDocuments = result.Bot?.SourceDocuments
                    }
                });
            }

            return RedirectToAction("Index", new { subjectId });
        }

        [HttpPost]
        public async Task<IActionResult> NewSession(int subjectId)
        {
            var sessionId = await _chatService.CreateSessionAsync(subjectId);
            return RedirectToAction("Index", new { subjectId, sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSession(int subjectId, int sessionId)
        {
            await _chatService.DeleteSessionAsync(subjectId, sessionId);
            return RedirectToAction("Index", new { subjectId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMember(int subjectId, string userId, string roleInSubject)
        {
            await _chatService.AddSubjectMemberAsync(subjectId, userId, roleInSubject);
            return RedirectToAction("Index", new { subjectId, tab = "members" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveMember(int subjectId, int membershipId)
        {
            await _chatService.RemoveSubjectMemberAsync(subjectId, membershipId);
            return RedirectToAction("Index", new { subjectId, tab = "members" });
        }

        [HttpGet]
        public async Task<IActionResult> AiStatus()
        {
            try
            {
                using var client = _httpClientFactory.CreateClient("AiService");
                using var response = await client.GetAsync("/");
                if (response.IsSuccessStatusCode)
                {
                    return Json(new
                    {
                        ready = true,
                        status = "ready",
                        message = "AI Engine san sang"
                    });
                }

                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    ready = false,
                    status = "error",
                    message = $"AI Engine tra ve HTTP {(int)response.StatusCode}"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    ready = false,
                    status = "starting",
                    message = "AI Engine chua san sang: " + ex.Message
                });
            }
        }

        private bool IsAjaxRequest()
        {
            return string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                || Request.Headers.Accept.Any(h => h?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true);
        }

        private static string NormalizeTab(string? tab, bool canManageSubject)
        {
            var value = (tab ?? "chat").Trim().ToLowerInvariant();
            if (canManageSubject && (value == "members" || value == "settings"))
                return value;

            return "chat";
        }
    }
}
