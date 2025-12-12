namespace Lab5WebAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int ClientId { get; set; }
        public Client Client { get; set; }

        public int TourId { get; set; }
        public Tour Tour { get; set; }

        public DateTime Date { get; set; }
    }
}
