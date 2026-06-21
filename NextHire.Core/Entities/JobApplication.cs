namespace NextHire.Core.Entities
{
    public enum ApplicationStatus
    {
        Pending,
        Reviewed,
        Accepted,
        Rejected
    }

    public class JobApplication
    {
        public Guid Id { get; set; }
        public DateTime AppliedOn { get; set; }
        public ApplicationStatus Status { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid JobId { get; set; }
        public Job Job { get; set; }

        public Guid CVId { get; set; }
        public CV CV { get; set; }
    }
}
