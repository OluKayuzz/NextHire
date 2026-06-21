using System.ComponentModel.DataAnnotations;

namespace NextHire.Core.Entities
{
    public class Job
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public string Location { get; set; }
        public string Requirements { get; set; }
        public DateTime PostedDate { get; set; }

        public Guid EmployerId { get; set; }
        public User Employer { get; set; }

        public ICollection<JobApplication> Applications { get; set; }
    }
}
