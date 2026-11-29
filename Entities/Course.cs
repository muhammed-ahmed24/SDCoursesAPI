using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SDCoursesAPI.Entities
{
    public class Course
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Crs_name { get; set; }

        [MaxLength(150)]
        public string? crs_desc { get; set; }

        public int? Duration { get; set; }
    }
}