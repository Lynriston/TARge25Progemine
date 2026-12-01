using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;

namespace TARge25Shop.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealestate_WhenReturnResult()
        {
            // Arrange
            RealestateDto dto = new()
            {
                Area = 120.5,
                Location = "Test Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };

            // Act
            var result = await Svc<IRealestateServices>().Create(dto);

            // Assert
            Assert.NotNull(result);

        }
    }
}
