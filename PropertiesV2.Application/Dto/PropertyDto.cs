namespace PropertiesV2.Application.Dto
{
    public class PropertyDto
    {
        public int PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public required string Address { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
