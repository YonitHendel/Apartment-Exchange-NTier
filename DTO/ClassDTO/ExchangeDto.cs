namespace DTO
{
    public class ExchangeDto
    {
        public int Id { get; set; }
        public DateTime From { get; set; } //StartDate
        public DateTime To { get; set; } //EndDate
        public int? FirstApartmentId { get; set; }
        public int? SecondApartmentId { get; set; }
    }
}