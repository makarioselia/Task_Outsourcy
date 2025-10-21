namespace DTOS
{
    public class CustomerCreateDto
    {
        public required string FullName { get; set; }
        public required string EmailAddress { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
