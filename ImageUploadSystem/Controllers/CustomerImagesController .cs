using ImageUploadSystem.Data;
using ImageUploadSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ImageUploadSystem.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CustomerImagesController : ControllerBase
	{
		private readonly ApplicationDbContext _context;
		private readonly IWebHostEnvironment _env;

		public CustomerImagesController(ApplicationDbContext context, IWebHostEnvironment env)
		{
			_context = context;
			_env = env;
		}


		[HttpPost("upload")]
		public async Task<IActionResult> Upload(int customerId, List<IFormFile> files)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

			var customer = await _context.Customers
					.Where(c => c.Id == customerId && c.UserId == userId)
					.FirstOrDefaultAsync();
			if (customer == null) return NotFound("Customer not found");

			var imagesCount = _context.CustomerImages.Count(ci => ci.CustomerId == customerId);
			if (imagesCount + files.Count > 10)
				return BadRequest("A customer cannot have more than 10 images");

			foreach (var file in files)
			{
				using var ms = new MemoryStream();
				await file.CopyToAsync(ms);

				var bytes = ms.ToArray();
				string base64String = Convert.ToBase64String(bytes);

				// Save Base64 string in DB
				_context.CustomerImages.Add(new CustomerImage
				{
					CustomerId = customerId,
					Base64Data = $"data:{file.ContentType};base64,{base64String}" // include content type prefix for <img src>
				});
			}

			await _context.SaveChangesAsync();
			return Ok(new { message = "Images uploaded successfully" });
		}


		[HttpGet("list/{customerId}")]
		public async Task<IActionResult> List(int customerId)
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

			var images = await _context.CustomerImages
				.Where(ci => ci.CustomerId == customerId && ci.Customer.UserId == userId)
				.Select(ci => new
				{
					ci.Id,
					ci.Base64Data
				})
				.ToListAsync();


			return Ok(images);
		}


		[HttpDelete("delete/{id}")]
		public async Task<IActionResult> Delete(int id)
		{
			var image = await _context.CustomerImages.FindAsync(id);
			if (image == null) return NotFound();

			_context.CustomerImages.Remove(image);
			await _context.SaveChangesAsync();

			return Ok(new { message = "Image deleted successfully" });
		}

	}
}
