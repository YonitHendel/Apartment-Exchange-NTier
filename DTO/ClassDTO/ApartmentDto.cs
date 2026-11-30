namespace DTO.ClassDTO
{
    public class ApartmentDto
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public int Rooms { get; set; } //NumberOfRooms
        public int MaxGuests { get; set; }
        public string? Details { get; set; } //Description
        public bool IsAvailable { get; set; }
        public int OwnerId { get; set; } //UserId
    }
}