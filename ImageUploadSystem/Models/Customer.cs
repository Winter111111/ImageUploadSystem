using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ImageUploadSystem.Models
{
	public class Customer
	{
		[Key]	
		public int Id { get; set; }

		[Required, MaxLength(150)]
		public string? Name { get; set; }

		public string UserId { get; set; } = string.Empty;

		public IdentityUser? User { get; set; }

		public ICollection<CustomerImage> Images { get; set; } = new List<CustomerImage>();
	}

}
