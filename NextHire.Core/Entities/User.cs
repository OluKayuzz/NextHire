using System.ComponentModel.DataAnnotations;

namespace NextHire.Core.Entities
{
    public enum UserRole
    {
        Candidate,
        Employer,
        Admin
    }

    public class User
    {
        [Key]
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }

        public ICollection<Job> PostedJobs { get; set; }    // If Employer
        public ICollection<JobApplication> Applications { get; set; } // If Candidate
    }
}
