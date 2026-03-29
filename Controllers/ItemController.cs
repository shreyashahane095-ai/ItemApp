using ItemApp.Data;
using ItemApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ItemApp.Controllers
{
    public class ItemController : Controller
    {
        private readonly AppDbContext _context;

        public ItemController(AppDbContext context)
        {
            _context = context;
        }

        // Recursive function to fetch items in tree structure
        private List<Item> GetItemTree(int? parentId = null)
        {
            // get items for the current parent
            var items = _context.Items.Where(i => i.ParentId == parentId).ToList();
            
            foreach (var i in items)
            {
                // recursively fetch children
                i.Children = GetItemTree(i.Id);
            }
            
            return items;
        }

        public IActionResult Index()
        {
            // Note: to ensure db is created on first run
            _context.Database.EnsureCreated();

            // Get top level items and their nested children using recursion
            var tree = GetItemTree(null);
            
            return View(tree);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Item i)
        {
            // Remove navigation properties from validation State
            ModelState.Remove("Parent");
            ModelState.Remove("Children");

            // Avoid FK constraint failure if user submits 0 or an invalid ID
            if (i.ParentId == 0)
            {
                i.ParentId = null;
            }

            if (i.ParentId.HasValue && !_context.Items.Any(x => x.Id == i.ParentId.Value))
            {
                ModelState.AddModelError("ParentId", "Parent ID does not exist. Leave empty for no parent.");
            }

            if (ModelState.IsValid)
            {
                _context.Items.Add(i);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(i);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var i = _context.Items.Find(id);
            if (i != null)
            {
                // simple delete
                _context.Items.Remove(i);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Process(int id)
        {
            var parent = _context.Items.Find(id);
            if (parent == null)
            {
                return NotFound();
            }

            ViewBag.ParentId = parent.Id;
            ViewBag.ParentName = parent.Name;
            
            return View();
        }

        [HttpPost]
        public IActionResult Process(int parentId, List<Item> children)
        {
            if (children != null && children.Count > 0)
            {
                foreach (var c in children)
                {
                    // basic validation
                    if (!string.IsNullOrEmpty(c.Name) && c.Weight > 0)
                    {
                        c.ParentId = parentId;
                        _context.Items.Add(c);
                    }
                }
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            
            return RedirectToAction("Process", new { id = parentId });
        }
    }
}
