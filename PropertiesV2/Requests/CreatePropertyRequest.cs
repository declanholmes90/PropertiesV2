namespace PropertiesV2.API.Requests
{
    public class CreatePropertyRequest
    {
        public string? PropertyName { get; set; }
        public string Address { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
