namespace DTOS
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string EmailAddress { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
