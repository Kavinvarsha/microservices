namespace SchoolManagement.RecordService.Models
{
    public class Record
    {
        public int Id { get; set; }

        // Student details
        public string StudentName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;

        // Marks / Score
        public int Score { get; set; }

        // Who created this record (Admin / Teacher)
        public string CreatedBy { get; set; } = string.Empty;

        // Optional: created date
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
