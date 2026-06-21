using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NextHire.Core.Entities
{
    public class CV
    {
        [Key]
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
        [ForeignKey("JobApplication")]
        public int JobID { get; set; }

        public ICollection<Job> PostedJobs { get; set; }    // If Employer
        public ICollection<JobApplication> Applications { get; set; } // If Candidate
    }
}
