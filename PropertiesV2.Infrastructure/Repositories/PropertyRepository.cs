using Microsoft.EntityFrameworkCore;
using PropertiesV2.Infrastructure.Data;
using PropertiesV2.Infrastructure.Entities;

namespace PropertiesV2.Infrastructure.Repositories
{
    public interface IPropertyRepository
    {
        Task<IList<PropertyEntity>> ListPropertiesAsync();
        Task<PropertyEntity?> GetPropertyByIdAsync(int propertyId);
        Task<PropertyEntity> CreatePropertyAsync(PropertyEntity property);
        Task<PropertyEntity> UpdatePropertyAsync(PropertyEntity property);
        Task DeletePropertyAsync(int propertyId);
    }

    public class PropertiesRepository : IPropertyRepository
    {
        private readonly PropertiesDbContext _context;

        public PropertiesRepository(PropertiesDbContext context)
        {
            _context = context;
        }

        public async Task<IList<PropertyEntity>> ListPropertiesAsync() =>
            await _context.Properties.AsNoTracking().OrderBy(p => p.PropertyId).ToListAsync();

        public Task<PropertyEntity?> GetPropertyByIdAsync(int propertyId) =>
            _context.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.PropertyId == propertyId);

        public async Task<PropertyEntity> CreatePropertyAsync(PropertyEntity property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
            return property;
        }

        public async Task<PropertyEntity> UpdatePropertyAsync(PropertyEntity property)
        {
            if(await _context.Properties.AnyAsync(p => p.PropertyId == property.PropertyId))
            {
                _context.Properties.Update(property);
                await _context.SaveChangesAsync();
                return property;
            }

            throw new KeyNotFoundException($"Property with ID {property.PropertyId} not found.");
        }

        public async Task DeletePropertyAsync(int propertyId)
        {
            var property = await _context.Properties.FindAsync(propertyId);
            if (property != null)
            {
                _context.Properties.Remove(property);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new KeyNotFoundException($"Property with ID {propertyId} not found.");
            }
        }
    }
}
