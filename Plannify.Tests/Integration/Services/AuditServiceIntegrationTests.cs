using Xunit;
using Moq;
using Plannify.Services;
using Plannify.Data;
using Plannify.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace Plannify.Tests.Integration.Services
{
    /// <summary>
    /// Integration Tests for AuditService
    /// 
    /// Tests cover:
    /// - Creating audit log entries
    /// - Logging CRUD operations
    /// - JSON serialization of values
    /// - Timestamp accuracy
    /// - Database persistence
    /// </summary>
    public class AuditServiceIntegrationTests
    {
        private readonly AppDbContext _dbContext;
        private readonly AuditService _auditService;

        public AuditServiceIntegrationTests()
        {
            // Initialize in-memory database for testing
            var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "AuditServiceTestDb-" + Guid.NewGuid().ToString())
                .Options;

            _dbContext = new AppDbContext(options);
            _auditService = new AuditService(_dbContext);
        }

        [Fact]
        public async Task LogAsync_WithValidData_CreatesAuditLogEntry()
        {
            // Arrange
            var action = "CREATE";
            var entity = "TimetableSlot";
            var entityId = "1";
            string oldValues = null;
            var newValues = @"{ ""Day"": ""Monday"", ""StartTime"": ""09:00"", ""EndTime"": ""10:00"" }";

            // Act
            await _auditService.LogAsync(action, entity, entityId, oldValues, newValues);

            // Assert
            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry);
            Assert.Equal("CREATE", auditEntry.Action);
            Assert.Equal("TimetableSlot", auditEntry.EntityName);
            Assert.Equal("1", auditEntry.EntityId);
            Assert.Null(auditEntry.OldValues);
            Assert.Equal(newValues, auditEntry.NewValues);
        }

        [Fact]
        public async Task LogAsync_WithUpdateOperation_LogsBothOldAndNewValues()
        {
            // Arrange
            var action = "UPDATE";
            var entity = "Teacher";
            var entityId = "5";
            var oldValues = @"{ ""FullName"": ""Dr. Smith"" }";
            var newValues = @"{ ""FullName"": ""Dr. John Smith"" }";

            // Act
            await _auditService.LogAsync(action, entity, entityId, oldValues, newValues);

            // Assert
            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry);
            Assert.Equal("UPDATE", auditEntry.Action);
            Assert.Equal(oldValues, auditEntry.OldValues);
            Assert.Equal(newValues, auditEntry.NewValues);
        }

        [Fact]
        public async Task LogAsync_WithDeleteOperation_LogsOldValues()
        {
            // Arrange
            var action = "DELETE";
            var entity = "TimetableSlot";
            var entityId = "10";
            var oldValues = @"{ ""SlotType"": ""Lecture"", ""ClassId"": 3 }";
            string newValues = null;

            // Act
            await _auditService.LogAsync(action, entity, entityId, oldValues, newValues);

            // Assert
            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry);
            Assert.Equal("DELETE", auditEntry.Action);
            Assert.Equal(oldValues, auditEntry.OldValues);
            Assert.Null(auditEntry.NewValues);
        }

        [Fact]
        public async Task LogAsync_WithComplexJson_SerializesCorrectly()
        {
            // Arrange
            var complexJson = @"{
                ""Id"": 1,
                ""Day"": ""Monday"",
                ""StartTime"": ""09:00:00"",
                ""EndTime"": ""10:00:00"",
                ""SlotType"": ""Lecture"",
                ""Notes"": ""Room change - use Building B"",
                ""ClassId"": 3,
                ""TeacherId"": 5,
                ""SubjectId"": 2,
                ""RoomId"": 7
            }";

            // Act
            await _auditService.LogAsync("CREATE", "TimetableSlot", "1", null, complexJson);

            // Assert
            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry);
            Assert.Contains("\"Day\": \"Monday\"", auditEntry.NewValues);
            Assert.Contains("\"SlotType\": \"Lecture\"", auditEntry.NewValues);
        }

        [Fact]
        public async Task LogAsync_MultipleOperations_AllLogged()
        {
            // Arrange & Act - Log 3 different operations
            await _auditService.LogAsync("CREATE", "Teacher", "1", null, @"{ ""Name"": ""Dr. Smith"" }");
            await _auditService.LogAsync("CREATE", "Subject", "10", null, @"{ ""Name"": ""Mathematics"" }");
            await _auditService.LogAsync("UPDATE", "Teacher", "1", @"{ ""Name"": ""Dr. Smith"" }", @"{ ""Name"": ""Dr. John Smith"" }");

            // Assert
            var auditEntries = await _dbContext.AuditLogs.ToListAsync();
            Assert.Equal(3, auditEntries.Count);
            
            Assert.Single(auditEntries.Where(x => x.Action == "CREATE" && x.EntityName == "Teacher"));
            Assert.Single(auditEntries.Where(x => x.Action == "CREATE" && x.EntityName == "Subject"));
            Assert.Single(auditEntries.Where(x => x.Action == "UPDATE" && x.EntityName == "Teacher"));
        }

        [Fact]
        public async Task LogAsync_TimestampIsCurrentTime()
        {
            // Arrange
            var beforeTime = DateTime.UtcNow;

            // Act
            await _auditService.LogAsync("CREATE", "Test", "1", null, "{}");

            var afterTime = DateTime.UtcNow;

            // Assert
            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry.Timestamp);
            Assert.True(auditEntry.Timestamp >= beforeTime);
            Assert.True(auditEntry.Timestamp <= afterTime);
        }

        [Fact]
        public async Task LogAsync_WithEmptyJson_HandlesGracefully()
        {
            // Act & Assert - Should not throw
            await _auditService.LogAsync("CREATE", "Dummy", "1", null, "{}");

            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry);
        }

        [Fact]
        public async Task LogAsync_WithLongEntityId_StoresFull Value()
        {
            // Arrange
            var longId = "TimetableSlot_2026_Spring_Room101_Teacher05_Subject03";

            // Act
            await _auditService.LogAsync("DELETE", "TimetableSlot", longId, @"{ ""Data"": ""test"" }", null);

            // Assert
            var auditEntry = await _dbContext.AuditLogs.FirstOrDefaultAsync();
            Assert.NotNull(auditEntry);
            Assert.Equal(longId, auditEntry.EntityId);
        }
    }
}
