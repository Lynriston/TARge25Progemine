using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;

namespace TARge25Shop.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        //Testime Create meetodit. Test õnnestub kui tagastab mitte null väärtuse. 
        [Fact]
        public async Task ShouldNot_AddEmptyRealestate_WhenReturnResult()
        {
            // Arrange
            RealestateDto dto = MockRealEstateData();

            // Act
            var result = await Svc<IRealestateServices>().Create(dto);

            // Assert
            Assert.NotNull(result);

        }

        //Testime detailAsync. Ei leia andmebaasist ülesse ankeeti
        [Fact]
        public async Task ShouldNot_GetRealestateById_WhenNotFound()
        {
            //Arrange
            Guid InvalidId = Guid.Parse("00000000-0000-0000-0000-000000000666");

            //Act
            var result = await Svc<IRealestateServices>().DetailAsync(InvalidId);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Should_GetRealestateById_WhenFound()
        {
            //Arrange
            RealestateDto dto = MockRealEstateDataWithGuid();
            //Act
            var createDto = await Svc<IRealestateServices>().Create(dto);
            var result = await Svc<IRealestateServices>().DetailAsync((Guid)createDto.Id);
            //Assert
            Assert.NotNull(result);
            Assert.Equal(createDto.Id, result.Id);
        }

        //Teha delete testimine ja Assert.Equal
        [Fact]
        public async Task Should_DeleteRealestateById_WhenIdIsEqual()
        {
            //Arrange
            RealestateDto dto = MockRealEstateDataWithGuid();

            //Act
            var createdDto = await Svc<IRealestateServices>().Create(dto);
            var deletedDto = await Svc<IRealestateServices>().Delete((Guid)createdDto.Id);
            var result = await Svc<IRealestateServices>().DetailAsync((Guid)createdDto.Id);

            //Assert
            Assert.Null(result);
            Assert.Equal(createdDto.Id, deletedDto.Id);
        }

        //Teha delete test 2 ja Assert.NotEqual 
        //ei kustuta valet ankeeti
        [Fact]
        public async Task ShouldNot_DeleteWrongRealEstate_WhenSeachById()
        {
            //Arrange
            RealestateDto dto = MockRealEstateDataWithGuid();
            RealestateDto wrongDto = MockRealEstateDataWithGuid();
            //Act
            var createdDto = await Svc<IRealestateServices>().Create(dto);
            var deletedDto = await Svc<IRealestateServices>().Delete((Guid)createdDto.Id);
            var createWrongDto = await Svc<IRealestateServices>().Create(wrongDto);
            var result = await Svc<IRealestateServices>().DetailAsync((Guid)createWrongDto.Id);
            //Assert
            Assert.NotNull(result.Id);
            Assert.NotEqual(wrongDto.Id, deletedDto.Id);
        }

        //Create testimine, aga NULL väärtustega sisestada andmed
        [Fact]
        public async Task ShouldNot_CreateRealEstateWithNullData_WhenReturnResult()
        {
            // Arrange
            RealestateDto dto = MockRealEstateDataWithNULLdata();

            //Act 
            var result = await Svc<IRealestateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Id != Guid.Empty);
        }

        private RealestateDto MockRealEstateData()
        {
            return new RealestateDto
            {
                Area = 150.0,
                Location = "Test Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

        private RealestateDto MockRealEstateDataWithGuid()
        {
            return new RealestateDto
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000435"),
                Area = 150.0,
                Location = "Test Location",
                RoomNumber = 1,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

        private RealestateDto MockRealEstateDataWithNULLdata()
        {
            return new RealestateDto
            {
                Area = null,
                Location = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
    }
}