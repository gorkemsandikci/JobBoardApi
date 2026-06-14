namespace Domain.Entities
{
    public class Application
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public int UserId { get; set; }
        public string CvUrl { get; set; }
        public DateTime AppliedAt { get; set; }
    }
}
