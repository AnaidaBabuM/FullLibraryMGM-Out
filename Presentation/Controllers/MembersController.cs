using Fulllibraryapp.Domain.Entities;
using Fulllibraryapp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Fulllibraryapp.Presentation.Controllers
{
    public class MembersController : Controller
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            // Logic from: member.asp - Provides a method to retrieve all members.
            var members = _memberService.GetAllMembers();
            return View(members);
        }

        public IActionResult Details(int id)
        {
            // Logic from: member.asp - Provides a method to retrieve a member by their ID.
            var member = _memberService.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Member member)
        {
            // Logic from: member.asp - Provides a method to add a new member.
            if (ModelState.IsValid)
            {
                _memberService.AddMember(member);
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public IActionResult Edit(int id)
        {
            // Logic from: member.asp - Provides a method to retrieve a member by their ID.
            var member = _memberService.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Member member)
        {
            // Logic from: member.asp - Provides a method to update an existing member's details.
            if (id != member.MemberID)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _memberService.UpdateMember(member);
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        public IActionResult Delete(int id)
        {
            // Logic from: member.asp - Provides a method to retrieve a member by their ID.
            var member = _memberService.GetMemberById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            // Logic from: member.asp - Provides a method to delete a member.
            _memberService.DeleteMember(id);
            return RedirectToAction(nameof(Index));
        }
    }
}