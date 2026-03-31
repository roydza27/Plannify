using Xunit;
using Moq;
using AutoMapper;
using Plannify.Domain.Entities;
using Plannify.Application.Services;
using Plannify.Application.Contracts;
using Plannify.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Plannify.Tests.Application.Services
{
    /// <summary>
    /// Unit Tests for TeacherService.GetWorkloadSummaryAsync
    /// 
    /// Tests cover:
    /// - Correct workload percentage calculation
    /// - Proper status color assignment
    /// - TimetableSlot counting accuracy
    /// - Error handling for edge cases
    /// - Null/empty data scenarios
    /// </summary>
    public class TeacherServiceGetWorkloadSummaryTests
    {
        private readonly Mock<ITeacherRepository> _mockTeacherRepository;
        private readonly Mock<ISemesterRepository> _mockSemesterRepository;
        private readonly Mock<AuditService> _mockAuditService;
        private readonly Mock<IMapper> _mockMapper;
        private readonly TeacherService _service;

        public TeacherServiceGetWorkloadSummaryTests()
        {
            _mockTeacherRepository = new Mock<ITeacherRepository>();
            _mockSemesterRepository = new Mock<ISemesterRepository>();
            _mockAuditService = new Mock<AuditService>();
            _mockMapper = new Mock<IMapper>();

            _service = new TeacherService(
                _mockTeacherRepository.Object,
                _mockSemesterRepository.Object,
                _mockAuditService.Object,
                _mockMapper.Object);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_WithActiveSemester_ReturnsWorkloadSummaries()
        {
            // Arrange
            var semester = new DomainSemester
            {
                Id = 1,
                AcademicYearId = 1,
                Name = "Spring 2026",
                StartDate = System.DateTime.Now,
                EndDate = System.DateTime.Now.AddMonths(4)
            };

            var teachers = new List<Teacher>
            {
                new Teacher
                {
                    Id = 1,
                    FullName = "Dr. Smith",
                    MaxWeeklyHours = 18,
                    Email = "smith@university.edu",
                    IsActive = true,
                    TimetableSlots = new List<TimetableSlot>()
                }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(12.5m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Single(result.Value);
            
            var summary = result.Value[0];
            Assert.Equal(1, summary.Id);
            Assert.Equal("Dr. Smith", summary.Name);
            Assert.Equal(18, summary.MaxHours);
            Assert.Equal(12.5m, summary.AssignedHours);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_CalculatesWorkloadPercentageCorrectly_LowWorkload()
        {
            // Arrange: 10 hours out of 18 = 55.56% → Green status
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher
                {
                    Id = 1,
                    FullName = "Dr. Johnson",
                    MaxWeeklyHours = 18,
                    IsActive = true
                }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(10m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var summary = result.Value[0];
            
            var expectedPercentage = (10m / 18m) * 100m;
            Assert.Equal(expectedPercentage, summary.WorkloadPercentage, 1); // Allow 1 decimal place variance
            Assert.Equal("Green", summary.Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_CalculatesWorkloadPercentageCorrectly_MediumWorkload()
        {
            // Arrange: 15 hours out of 18 = 83.33% → Orange status
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher
                {
                    Id = 1,
                    FullName = "Dr. Williams",
                    MaxWeeklyHours = 18,
                    IsActive = true
                }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(15m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var summary = result.Value[0];
            
            var expectedPercentage = (15m / 18m) * 100m;
            Assert.Equal(expectedPercentage, summary.WorkloadPercentage, 1);
            Assert.Equal("Orange", summary.Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_CalculatesWorkloadPercentageCorrectly_HighWorkload()
        {
            // Arrange: 18 hours out of 18 = 100% → Red status
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher
                {
                    Id = 1,
                    FullName = "Dr. Brown",
                    MaxWeeklyHours = 18,
                    IsActive = true
                }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(18m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var summary = result.Value[0];
            
            var expectedPercentage = 100m;
            Assert.Equal(expectedPercentage, summary.WorkloadPercentage);
            Assert.Equal("Red", summary.Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_WithMultipleTeachers_ReturnsAllSummaries()
        {
            // Arrange: 3 teachers with different workload levels
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, FullName = "Dr. Smith", MaxWeeklyHours = 18, IsActive = true },
                new Teacher { Id = 2, FullName = "Dr. Johnson", MaxWeeklyHours = 20, IsActive = true },
                new Teacher { Id = 3, FullName = "Dr. Williams", MaxWeeklyHours = 16, IsActive = true }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(10m); // Green

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(2, 1))
                .ReturnsAsync(16m); // Orange

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(3, 1))
                .ReturnsAsync(16m); // Red

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(3, result.Value.Count);
            
            Assert.Equal("Green", result.Value[0].Status);
            Assert.Equal("Orange", result.Value[1].Status);
            Assert.Equal("Red", result.Value[2].Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_WithNoActiveSemester_ReturnsFailure()
        {
            // Arrange
            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync((DomainSemester)null);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.False(result.IsSuccess);
            Assert.NotNull(result.Error);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_WithNoActiveTeachers_ReturnsEmptyList()
        {
            // Arrange
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var emptyTeachers = new List<Teacher>();

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(emptyTeachers);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Value);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_CountsTimetableSlotsCorrectly()
        {
            // Arrange
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var slot1 = new TimetableSlot { Id = 1, SemesterId = 1 };
            var slot2 = new TimetableSlot { Id = 2, SemesterId = 1 };
            var slot3 = new TimetableSlot { Id = 3, SemesterId = 2 }; // Different semester
            
            var teachers = new List<Teacher>
            {
                new Teacher
                {
                    Id = 1,
                    FullName = "Dr. Miller",
                    MaxWeeklyHours = 18,
                    IsActive = true,
                    TimetableSlots = new List<TimetableSlot> { slot1, slot2, slot3 }
                }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(12m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            var summary = result.Value[0];
            Assert.Equal(2, summary.TimetableSlotsCount); // Only slots in current semester
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_StatusBoundaries_Exactly70Percent()
        {
            // Arrange: Exactly 70% workload should be Green
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, FullName = "Dr. Test", MaxWeeklyHours = 100, IsActive = true }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(70m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Green", result.Value[0].Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_StatusBoundaries_Exactly71Percent()
        {
            // Arrange: 71% workload should be Orange (71-90%)
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, FullName = "Dr. Test", MaxWeeklyHours = 100, IsActive = true }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(71m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Orange", result.Value[0].Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_StatusBoundaries_Exactly90Percent()
        {
            // Arrange: 90% workload should be Orange
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, FullName = "Dr. Test", MaxWeeklyHours = 100, IsActive = true }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(90m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Orange", result.Value[0].Status);
        }

        [Fact]
        public async Task GetWorkloadSummaryAsync_StatusBoundaries_Exactly91Percent()
        {
            // Arrange: 91% workload should be Red (91%+)
            var semester = new DomainSemester { Id = 1, Name = "Spring 2026" };
            var teachers = new List<Teacher>
            {
                new Teacher { Id = 1, FullName = "Dr. Test", MaxWeeklyHours = 100, IsActive = true }
            };

            _mockSemesterRepository
                .Setup(x => x.GetCurrentSemesterAsync())
                .ReturnsAsync(semester);

            _mockTeacherRepository
                .Setup(x => x.GetActiveAsync())
                .ReturnsAsync(teachers);

            _mockTeacherRepository
                .Setup(x => x.GetAllocatedHoursAsync(1, 1))
                .ReturnsAsync(91m);

            // Act
            var result = await _service.GetWorkloadSummaryAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Red", result.Value[0].Status);
        }
    }
}
