using Developer.Test.Web.Models;
using Developer.Test.Web.Services;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Developer.Tests.UnitTest
{
    public class UserServiceTests
    {
        private readonly Mock<IUserService> _userService;

        public UserServiceTests()
        {
            _userService = new Mock<IUserService>();
        }

        [Fact]
        public async Task Get_User_By_Id_Should_Return_User()
        {
            var userId = Guid.NewGuid();
            var expectedUser = new User { Id = userId, Name = "John", Surname = "Doe", CellPhoneNumber = "0712345678" };
            _userService.Setup(x => x.GetUserById(userId)).ReturnsAsync(expectedUser);

            var result = await _userService.Object.GetUserById(userId);

            Assert.Equal(expectedUser, result);

        }

        [Fact]
        public async Task Get_All_Users_Should_Return_List_Of_Users()
        {
            var expectedUsers = new List<User>
            {
                new User { Id = Guid.NewGuid(), Name = "John", Surname = "Doe", CellPhoneNumber = "0712345678" },
                new User { Id = Guid.NewGuid(), Name = "Jane", Surname = "Smith", CellPhoneNumber = "0712345448" }
            };
            _userService.Setup(x => x.GetAllUsers()).ReturnsAsync(expectedUsers);
            var result = await _userService.Object.GetAllUsers();
            Assert.Equal(expectedUsers, result);
        }

        [Fact]
        public async Task Add_User_Should_Return_True()
        {
            var newUser = new User { Id = Guid.NewGuid(), Name = "John", Surname = "Doe", CellPhoneNumber = "0712345678" };
            _userService.Setup(x => x.AddUser(newUser)).ReturnsAsync(true);
            var result = await _userService.Object.AddUser(newUser);
            Assert.True(result);
        }


        [Fact]
        public async Task Update_User_Should_Return_True()
        {
            var existingUser = new User { Id = Guid.NewGuid(), Name = "John Doe" };
            _userService.Setup(x => x.UpdateUser(existingUser)).ReturnsAsync(true);
            var result = await _userService.Object.UpdateUser(existingUser);
            Assert.True(result);
        }

        [Fact]

        public async Task Delete_User_Should_Return_True()
        {
            var userId = Guid.NewGuid();
            _userService.Setup(x => x.DeleteUser(userId)).ReturnsAsync(true);
            var result = await _userService.Object.DeleteUser(userId);
            Assert.True(result);
        }
    }
}
