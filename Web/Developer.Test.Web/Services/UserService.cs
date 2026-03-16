using Developer.Test.Web.Models;
using Microsoft.Extensions.Options;
using System.Xml;
using System.Xml.Linq;
using static Developer.Test.Web.Services.UserService;

namespace Developer.Test.Web.Services
{

    public class UserService : IUserService
    {
        private readonly FileSettings _fileSettings;
        private readonly XmlDocument _document;
        private readonly ILogger<UserService> _logger;
        public UserService(IOptions<FileSettings> fileSettings, ILogger<UserService> logger)
        {
            _fileSettings = fileSettings.Value;

            if (Path.Exists(_fileSettings.FilePath))
            {
                _document = new XmlDocument();
                _document.Load(_fileSettings.FilePath);
            }
            else
            {
                _document = new XmlDocument();
                var root = _document.CreateElement(nameof(User));
                _document.AppendChild(root);
                _document.Save(_fileSettings.FilePath);
            }

            _logger = logger;
        }
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            try
            {
                XDocument _document = XDocument.Load(_fileSettings.FilePath);

                var users = _document.Root.Elements(nameof(User)).Select(x => new User
                {
                    Id = (Guid)x.Element(nameof(User.Id)),
                    Name = (string)x.Element(nameof(User.Name)),
                    Surname = (string)x.Element(nameof(User.Surname)),
                    CellPhoneNumber = (string)x.Element(nameof(User.CellPhoneNumber))
                });

                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError($"There was an error on function GetAllUsers; {ex.Message}", ex);
                return null!;
            }
        }

        public async Task<User> GetUserById(Guid id)
        {
            try
            {
                XDocument _document = XDocument.Load(_fileSettings.FilePath);
                var userElement = _document.Root.Elements(nameof(User))
                    .FirstOrDefault(x => (Guid)x.Element(nameof(User.Id)) == id);
                var user = new User
                {
                    Id = (Guid)userElement.Element(nameof(User.Id)),
                    Name = (string)userElement.Element(nameof(User.Name)),
                    Surname = (string)userElement.Element(nameof(User.Surname)),
                    CellPhoneNumber = (string)userElement.Element(nameof(User.CellPhoneNumber))
                };
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError($"There was an error on function GetUserById: {ex.Message}", ex);
                return null!;
            }
        }

        public async Task<bool> AddUser(User user)
        {
            try
            {
                user.Id = Guid.NewGuid();
                XDocument _document = XDocument.Load(_fileSettings.FilePath);
                var newUser = new XElement(nameof(User),
                    new XElement(nameof(User.Id), user.Id),
                    new XElement(nameof(User.Name), user.Name),
                    new XElement(nameof(User.Surname), user.Surname),
                    new XElement(nameof(User.CellPhoneNumber), user.CellPhoneNumber));
                _document.Root.Add(newUser);
                _document.Save(_fileSettings.FilePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"There was an error on function AddUser; {ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> UpdateUser(User user)
        {
            try
            {
                XDocument _document = XDocument.Load(_fileSettings.FilePath);
                var userElement = _document.Root.Elements(nameof(User))
                    .FirstOrDefault(x => (Guid)x.Element(nameof(User.Id)) == user.Id);
                if (userElement != null)
                {
                    userElement.Element(nameof(User.Name)).Value = user.Name;
                    userElement.Element(nameof(User.Surname)).Value = user.Surname;
                    userElement.Element(nameof(User.CellPhoneNumber)).Value = user.CellPhoneNumber;
                    _document.Save(_fileSettings.FilePath);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"There was an error on function UpdateUser; {ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> DeleteUser(Guid id)
        {
            try
            {
                XDocument _document = XDocument.Load(_fileSettings.FilePath);
                var userElement = _document.Root.Elements(nameof(User))
                    .FirstOrDefault(x => (Guid)x.Element(nameof(User.Id)) == id);
                if (userElement != null)
                {
                    userElement.Remove();
                    _document.Save(_fileSettings.FilePath);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"There was an error on function DeleteUser; {ex.Message}", ex);
                return false;
            }

        }

    }
}
