using ImageUploadSystem.Data;
using ImageUploadSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ImageUploadSystem.Controllers
{
	public class CustomerController : Controller
	{
		public async Task<IActionResult> CustomerImages()
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

			var customers = await _context.Customers
				.Where(c => c.UserId == userId)
				.ToListAsync();

			return View("CustomerImages", customers);
		}

		private readonly ApplicationDbContext _context;

		public CustomerController(ApplicationDbContext context)
		{
			_context = context;
		}

		// GET: /Customer
		public async Task<IActionResult> Index()
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

			var customers = await _context.Customers
				.Where(c => c.UserId == userId)
				.ToListAsync();

			return View(customers);
		}

		// GET: /Customer/Details/5
		public async Task<IActionResult> Details(int id)
		{
			var customer = await _context.Customers
				.Include(c => c.Images)
				.FirstOrDefaultAsync(c => c.Id == id);

			if (customer == null) return NotFound();

			return View(customer);
		}

		// GET: /Customer/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: /Customer/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(Customer customer)
		{
			
			if (ModelState.IsValid)
			{
				// Get logged-in user's ID
				var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

				if (!string.IsNullOrEmpty(userId))
				{
					customer.UserId = userId;
				}

				_context.Add(customer);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			return View(customer);
		}

		// GET: /Customer/Edit/5
		public async Task<IActionResult> Edit(int id)
		{
			var customer = await _context.Customers.FindAsync(id);
			if (customer == null) return NotFound();
			return View(customer);
		}

		// POST: /Customer/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Customer customer)
		{
			if (id != customer.Id) return NotFound();

			if (ModelState.IsValid)
			{
				try
				{
					// Get logged-in user's ID
					var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

					if (!string.IsNullOrEmpty(userId))
					{
						customer.UserId = userId;
					}

					_context.Update(customer);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!_context.Customers.Any(c => c.Id == id))
						return NotFound();
					throw;
				}
				return RedirectToAction(nameof(Index));
			}
			return View(customer);
		}

		// GET: /Customer/Delete/5
		public async Task<IActionResult> Delete(int id)
		{
			var customer = await _context.Customers.FindAsync(id);
			if (customer == null) return NotFound();
			return View(customer);
		}

		// POST: /Customer/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			var customer = await _context.Customers
				.Include(c => c.Images)
				.FirstOrDefaultAsync(c => c.Id == id);

			if (customer != null)
			{
				_context.CustomerImages.RemoveRange(customer.Images); // delete images
				_context.Customers.Remove(customer);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction(nameof(Index));
		}
	}
}

