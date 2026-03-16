using Developer.Test.Api.Context;
using Developer.Test.Api.Services;
using Moq;


namespace Developer.Tests.UnitTest
{
    public class StudentServiceTest
    {

        private readonly Mock<StudentDbContext> _stdContext;
        private StudentService _stdService;

        public StudentServiceTest()
        {
            _stdContext = new Mock<StudentDbContext>();
        }
    }
}
