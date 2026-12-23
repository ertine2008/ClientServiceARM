namespace ClientServiceARM
{
    public class Consultation
    {
        public int Id { get; set; }
        public string Person { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Today;
        public string Question { get; set; } = "";
        public string Status { get; set; } = "принято";
    }
}
