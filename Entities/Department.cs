using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;

namespace SDCoursesAPI.Entities
{
    public class Department
    {
        [Key]
        [JsonIgnore]
        public int stID { get; set; }

        [Required]
        [JsonProperty("departmentName")]
        public string Name { get; set; } = string.Empty;

        [JsonIgnore]
        public List<Course> Courses { get; set; }
            = new List<Course>();

        [NotMapped]
        [JsonProperty("coursesCount")]
        public int CoursesCount => Courses.Count;
    }
}