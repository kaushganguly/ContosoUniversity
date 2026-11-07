using System.Linq;
using ContosoUniversity.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ContosoUniversity.Tests.Data
{
    public class DbInitializerTests
    {
        private static SchoolContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<SchoolContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new SchoolContext(options);
        }

        [Fact]
        public void Initialize_SeedsStudentsInstructorsDepartmentsCoursesAndEnrollments()
        {
            using var context = CreateContext(nameof(Initialize_SeedsStudentsInstructorsDepartmentsCoursesAndEnrollments));

            DbInitializer.Initialize(context);

            Assert.True(context.Students.Count() > 0);
            Assert.True(context.Instructors.Count() > 0);
            Assert.True(context.Departments.Count() > 0);
            Assert.True(context.Courses.Count() > 0);
            Assert.True(context.Enrollments.Count() > 0);
            Assert.True(context.OfficeAssignments.Count() > 0);
            Assert.True(context.CourseAssignments.Count() > 0);
        }

        [Fact]
        public void Initialize_CalledTwice_DoesNotDuplicateSeedData()
        {
            using var context = CreateContext(nameof(Initialize_CalledTwice_DoesNotDuplicateSeedData));

            DbInitializer.Initialize(context);
            var studentCountAfterFirstRun = context.Students.Count();

            DbInitializer.Initialize(context);
            var studentCountAfterSecondRun = context.Students.Count();

            Assert.Equal(studentCountAfterFirstRun, studentCountAfterSecondRun);
        }

        [Fact]
        public void Initialize_DepartmentsHaveAdministratorAssigned()
        {
            using var context = CreateContext(nameof(Initialize_DepartmentsHaveAdministratorAssigned));

            DbInitializer.Initialize(context);

            var englishDepartment = context.Departments.Single(d => d.Name == "English");
            Assert.NotNull(englishDepartment.InstructorID);
        }
    }
}
