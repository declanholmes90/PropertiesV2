using AutoFixture;
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace PropertiesV2.UnitTests.MappingTests
{
    public class CreatePropertiesMappingTests
    {
        private readonly IMapper _mapper;
        private readonly IFixture _fixture;

        public CreatePropertiesMappingTests()
        {
            var config = new MapperConfiguration(configure => configure.AddMaps(typeof(CreatePropertyRequest), typeof(CreatePropertyCommand)), NullLoggerFactory.Instance);
            _mapper = config.CreateMapper();
            _fixture = new Fixture();
        }

        public void Profile_RequestMapsCorrectlyToCommand()
        {
           var request = _fixture.Build<CreatePropertyRequest>
        }
    }
}
