using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceLayer.Services;

namespace PresentationLayer.Controllers
{
    public class DocumentsController : Controller
    {
        private readonly IDocumentService _documentService;
        private readonly ISubjectService _subjectService;

        public DocumentsController(IDocumentService documentService, ISubjectService subjectService)
        {
            _documentService = documentService;
            _subjectService = subjectService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _documentService.GetAllAsync());
        }

        public IActionResult Create()
        {
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int subjectId, IFormFile file, string? returnUrl = null)
        {
            var result = await _documentService.UploadAndIndexAsync(subjectId, file, returnUrl);

            if (result.Status == "Failed" && result.DocumentId == 0)
            {
                ModelState.AddModelError("file", result.Message);
                if (IsAjaxRequest())
                {
                    Response.StatusCode = StatusCodes.Status400BadRequest;
                    return Json(new { status = result.Status, indexed = result.Indexed, chunks = result.Chunks, message = result.Message });
                }

                if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
                await LoadSubjectsAsync(subjectId);
                return View();
            }

            if (IsAjaxRequest())
            {
                return Json(new
                {
                    status = result.Status,
                    indexed = result.Indexed,
                    chunks = result.Chunks,
                    message = result.Message,
                    documentId = result.DocumentId,
                    fileName = result.FileName,
                    returnUrl = string.IsNullOrEmpty(returnUrl) ? Url.Action(nameof(Index)) : returnUrl
                });
            }

            if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var document = await _documentService.GetByIdAsync(id.Value);
            if (document == null) return NotFound();
            return View(document);
        }

        [HttpGet]
        public async Task<IActionResult> Chunks(int id, int offset = 0, int limit = 8)
        {
            var inspector = await _documentService.GetChunkInspectorAsync(id, offset, limit);
            return inspector == null
                ? StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Không đọc được vector index từ AI Service." })
                : Json(inspector);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, string? returnUrl = null)
        {
            if (!await _documentService.DeleteAsync(id))
                return Forbid();

            if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSubjectsAsync(int? selectedId = null)
        {
            var subjects = await _subjectService.GetAllAsync();
            ViewData["SubjectId"] = new SelectList(subjects, "Id", "Name", selectedId);
        }

        private bool IsAjaxRequest()
        {
            return string.Equals(Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
                || Request.Headers.Accept.Any(h => h?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true);
        }
    }
}
