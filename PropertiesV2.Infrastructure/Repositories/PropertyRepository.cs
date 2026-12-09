using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Infrastructure.Repositories
{
    public interface IPropertyRepository
    {
        Task<IList<PropertyEntity>> ListPropertiesAsync();
        Task<PropertyEntity?> GetPropertyByIdAsync(int propertyId);
        Task<PropertyEntity> CreatePropertyAsync(PropertyEntity property);
    }

    public class PropertiesRepository : IPropertyRepository
    {
        private readonly List<PropertyEntity> _properties;
        public PropertiesRepository()
        {
            _properties = new List<PropertyEntity>
                {
                    new PropertyEntity
                    {
                        PropertyId = 1,
                        PropertyName = "Property 1",
                        Address = "123 Main St",
                        Price = 100000,
                        Description = "A beautiful property"
                    },
                    new PropertyEntity
                    {
                        PropertyId = 2,
                        PropertyName = "Property 2",
                        Address = "456 Elm St",
                        Price = 200000,
                        Description = "A spacious property"
                    }
                };
        }

        public Task<IList<PropertyEntity>> ListPropertiesAsync()
        {
            return Task.FromResult((IList<PropertyEntity>)_properties);
        }

        public Task<PropertyEntity?> GetPropertyByIdAsync(int propertyId)
        {
            var property = _properties.FirstOrDefault(item => item.PropertyId == propertyId);
            return Task.FromResult(property);
        }

        public Task<PropertyEntity> CreatePropertyAsync(PropertyEntity property)
        {
            property.PropertyId = _properties.Max(p => p.PropertyId) + 1;
            _properties.Add(property);
            return Task.FromResult(property);
        }
    }
}
