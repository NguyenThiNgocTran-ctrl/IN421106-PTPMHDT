using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Events;

public class EventQueryAndUpdateTests
{
    [Fact]
    public async Task GetEvents_WithClubFilter_PassesFilterAndReturnsTotal()
    {
        var clubId = Guid.NewGuid();
        var ev = Event.Create("Workshop A", clubId, DateTime.UtcNow.AddDays(5), 50);
        var repo = new Mock<IEventRepository>();
        repo.Setup(r => r.GetPagedAsync(clubId, 2, 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([ev], 12));

        var handler = new GetEventsQueryHandler(repo.Object);
        var result = await handler.HandleAsync(new GetEventsQuery(clubId, Page: 2, PageSize: 5));

        result.Items.Should().HaveCount(1);
        result.Total.Should().Be(12);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(5);
        repo.Verify(r => r.GetPagedAsync(clubId, 2, 5, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0, 10, 1, 10)]
    [InlineData(-3, 0, 1, 1)]
    [InlineData(2, 1000, 2, 100)]
    public async Task GetEvents_WithOutOfRangePaging_ClampsValues(
        int inputPage, int inputPageSize, int expectedPage, int expectedPageSize)
    {
        var repo = new Mock<IEventRepository>();
        repo.Setup(r => r.GetPagedAsync(null, expectedPage, expectedPageSize, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Array.Empty<Event>(), 0));

        var handler = new GetEventsQueryHandler(repo.Object);
        var result = await handler.HandleAsync(new GetEventsQuery(null, inputPage, inputPageSize));

        result.Page.Should().Be(expectedPage);
        result.PageSize.Should().Be(expectedPageSize);
        repo.Verify(r => r.GetPagedAsync(null, expectedPage, expectedPageSize, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateEvent_WithValidData_ChangesFieldsAndSaves()
    {
        var ev = Event.Create("Sự kiện cũ", Guid.NewGuid(), DateTime.UtcNow.AddDays(3), 30);
        var newStart = DateTime.UtcNow.AddDays(10);
        var repo = new Mock<IEventRepository>();
        repo.Setup(r => r.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ev);

        var handler = new UpdateEventCommandHandler(repo.Object);
        var result = await handler.HandleAsync(new UpdateEventCommand(ev.Id, "Sự kiện mới", "Hội trường B", newStart, 100));

        result.Name.Should().Be("Sự kiện mới");
        result.Location.Should().Be("Hội trường B");
        result.StartTime.Should().Be(newStart);
        result.Capacity.Should().Be(100);
        repo.Verify(r => r.UpdateAsync(ev, It.IsAny<CancellationToken>()), Times.Once);
    }
}