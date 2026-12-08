using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.Data.Migrations;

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

        [Fact]
        public async Task ShouldNot_AddNullRealEstate_WhenDidNotAddData()
        {
            //Arrange
            var first = MockRealEstateDataWithNULLdata();
            //Act

            //Assert
            await Assert.ThrowsAsync<DbUpdateException>( () => Svc<IRealestateServices>().Create(first));
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataTypeIsValid()
        {
            //Arrange
            var dto = MockRealEstateData();

            //Act
            var result = await Svc<IRealestateServices>().Create(dto);

            //Assert
            Assert.IsType<int>(result.RoomNumber);
            Assert.IsType<string>(result.Location);
            Assert.IsType<DateTime>(result.CreatedAt);

            //IsType kasutada RoomNumber, Location ja CreatedAt
        }

        [Fact]
        public async Task Should_DeleteRelatedImages_WhenDeleteRealEstate()
        {
            //Arrange
            var dto = MockRealEstateData();
            var createdDto = await Svc<IRealestateServices>().Create(dto);
            //lisate ankeedi DB ja alles siis lisanduvad pildid ankeedile juurde

            
            var db = Svc<TARge25ShopContext>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = createdDto.Id,
                ImageTitle = "kitchen.jpg",
                ImageData = new byte[] { 0x01, 0x02, 0x03 },
            });
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = createdDto.Id,
                ImageTitle = "livingroom.jpg",
                ImageData = new byte[] { 0x01, 0x02, 0x03 },
            });
            await db.SaveChangesAsync();
            //Act
            //kutsume ankeedi koos piltidega ära
            await Svc<IRealestateServices>().Delete((Guid)createdDto.Id);

            //Assert kontrollib, kas see on ära kustutatud
            var leftovers = await db.FileToDatabases
                .Where(x => x.RealEstateId == (Guid)createdDto.Id)
                .ToListAsync();

            Assert.Empty(leftovers);
        }

        [Theory]
        [InlineData(55.3, 2, "Tallinn", "Appartment")]
        [InlineData(120.0, 4, "Tartu", "House")]
        public async Task Should_CreateRealEstate_WithProvidedValues(double area, int roomNumber, string location, string buildingType)
        {
            var dto = new RealestateDto
            {
                Area = area,
                RoomNumber = roomNumber,
                Location = location,
                BuildingType = buildingType,
            };

            var result = await Svc<IRealestateServices>().Create(dto);

            Assert.NotNull(result);
            Assert.Equal(area, result.Area);
            Assert.Equal(roomNumber, result.RoomNumber);
            Assert.Equal(buildingType, result.BuildingType);
            Assert.InRange(result.RoomNumber, 1, 20);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Should_ReturnRealEstate_WhenSearchById(bool objectExists)
        {
            //Arrange
            Guid id;

            if (objectExists)
            {
                var created = await Svc<IRealestateServices>().Create(
                    new RealestateDto
                    {
                        Area = 75.0,
                        RoomNumber = 3,
                        Location = "Asd",
                        BuildingType = "House"
                    });

                id = (Guid)created.Id;
            }
            else
            {
                id = Guid.NewGuid();
            }

            //asct
            var result = await Svc<IRealestateServices>().DetailAsync(id);

            //Assert
            //if ja else teha
            if (objectExists)
            {

                Assert.Equal(id, result.Id);
            }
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
                RoomNumber = null,
                BuildingType = null,
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
    }
}