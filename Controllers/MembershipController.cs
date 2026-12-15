using GymSystem_01.Services.Classes;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem_01.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }
        private async Task LoadListsAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var memberships = await membershipService.GetAllMembershipAsync();
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadListsAsync(ct);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMembership, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can't create this membership.");
            }

            await LoadListsAsync(ct);          
            return View(createMembership);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            var result = await membershipService.CancelMembershipAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled successfully.";
            else
                TempData["ErrorMessage"] = "Can't cancel this membership.";

            return RedirectToAction(nameof(Index));
        }
    }
}
