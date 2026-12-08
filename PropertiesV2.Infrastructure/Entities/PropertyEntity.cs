using System;
using System.Collections.Generic;
using System.Text;

namespace PropertiesV2.Infrastructure.Entities
{
    public class PropertyEntity
    {
        public required int PropertyId { get; set; }
        public string? PropertyName { get; set; }
        public required string Address { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
    }
}
