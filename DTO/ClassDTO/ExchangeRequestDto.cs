namespace DTO.ClassDTO
{
    public class ExchangeRequestDto
    {
        public int Id { get; set; }
        public int? RequesterId { get; set; }
        public int ApartmentId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime Date { get; set; } //RequestDate
    }
}