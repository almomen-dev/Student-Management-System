using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices; 

namespace StudentManagement.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Range(18,30)]
        public int Age { get; set; }

        [MaxLength(100)]
        public string Department { get; set; }
    }

  
}
