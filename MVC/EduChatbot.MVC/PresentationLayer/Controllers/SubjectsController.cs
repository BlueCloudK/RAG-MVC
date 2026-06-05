using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Models;
using ServiceLayer.Services;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class SubjectsController : Controller
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        // GET: Subjects
        public async Task<IActionResult> Index()
        {
            return View(await _subjectService.GetAllAsync());
        }

        // GET: Subjects/Create
        [Authorize(Roles = AuthConstants.Admin)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AuthConstants.Admin)]
        public async Task<IActionResult> Create([Bind("Id,Name,Code")] SubjectInput subject)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _subjectService.CreateAsync(subject);
                }
                catch (InvalidOperationException ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
                return RedirectToAction("Index", "Home");
            }
            return RedirectToAction("Index", "Home");
        }

        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var subject = await _subjectService.GetByIdAsync(id.Value);
            if (subject == null) return NotFound();
            return View(subject);
        }

        // POST: Subjects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Code")] SubjectInput subject, string? returnUrl = null)
        {
            if (id != subject.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (!await _subjectService.UpdateAsync(subject)) return NotFound();
                if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
                return RedirectToAction(nameof(Index));
            }
            return View(subject);
        }

        // GET: Subjects/Delete/5
        [Authorize(Roles = AuthConstants.Admin)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var subject = await _subjectService.GetByIdAsync(id.Value);
            if (subject == null) return NotFound();
            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = AuthConstants.Admin)]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _subjectService.DeleteAsync(id);
            return RedirectToAction("Index", "Home");
        }
    }
}
