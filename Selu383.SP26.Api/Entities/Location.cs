using System.ComponentModel.DataAnnotations;  //Sharing knowledge with team... this allows for the use of data annotation attributes like [Required] and [MaxLength]

namespace Selu383.SP26.Api.Entities
{
    public class Location
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;  //Knowledge Share: string.empty is used to avoid creating a null item. Creates "" string instead of null

        [Required]
        public string Address { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int TableCount { get; set; }
    }
}
