using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ImageUploadSystem.Models
{
	public class CustomerImage
	{
		[Key]
		public int Id { get; set; }

		// Instead of FilePath
		public string Base64Data { get; set; } = string.Empty;

		[Required]
		public int CustomerId { get; set; }

		[ForeignKey(nameof(CustomerId))]
		public Customer? Customer { get; set; }
	}
}
