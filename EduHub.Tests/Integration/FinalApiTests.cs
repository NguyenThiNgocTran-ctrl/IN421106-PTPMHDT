using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;

namespace EduHub.Tests.Integration;

/// <summary>Integration test cho các tính năng của bài tập lớn.</summary>
[Collection("api")]
public class FinalApiTests(ApiFactory factory)
{
    private readonly HttpClient _admin = factory.ClientWith(factory.AdminToken);
    private readonly HttpClient _member = factory.ClientWith(factory.MemberToken);

    [Fact]
    public async Task Seed_HasAtLeast3Clubs5EventsAnd10Members()
    {
        var clubs = await _admin.GetFromJsonAsync<JsonElement>("/api/clubs");
        clubs.GetArrayLength().Should().BeGreaterThanOrEqualTo(3);

        var events = await _admin.GetFromJsonAsync<JsonElement>("/api/events?page=1&pageSize=20");
        events.GetProperty("total").GetInt32().Should().BeGreaterThanOrEqualTo(5);

        var members = await _admin.GetFromJsonAsync<JsonElement>("/api/members?page=1&pageSize=50");
        members.GetProperty("total").GetInt32().Should().BeGreaterThanOrEqualTo(10);
    }

    [Fact]
    public async Task GetEvents_WithPagingAndClubFilter_ReturnsRequestedPage()
    {
        var clubs = await _admin.GetFromJsonAsync<JsonElement>("/api/clubs");
        var firstClubId = clubs[0].GetProperty("id").GetGuid();

        var res = await _member.GetAsync($"/api/events?clubId={firstClubId}&page=1&pageSize=2");
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("page").GetInt32().Should().Be(1);
        body.GetProperty("pageSize").GetInt32().Should().Be(2);
        body.GetProperty("items").GetArrayLength().Should().BeLessThanOrEqualTo(2);
    }

    [Fact]
    public async Task Members_AsMember_Returns403()
    {
        var memberRes = await _member.GetAsync("/api/members");
        memberRes.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var adminRes = await _admin.GetAsync("/api/members");
        adminRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await adminRes.Content.ReadAsStringAsync();
        content.ToLowerInvariant().Should().NotContain("passwordhash");
    }

    [Fact]
    public async Task Register_ThenDuplicate_Returns201ThenConflictProblemDetails()
    {
        var clubs = await _admin.GetFromJsonAsync<JsonElement>("/api/clubs");
        var clubId = clubs[0].GetProperty("id").GetGuid();

        var createEvRes = await _admin.PostAsJsonAsync("/api/events", new
        {
            name = "Sự kiện Test Trùng Đăng Ký",
            clubId,
            location = "Phòng 101",
            startTime = DateTime.UtcNow.AddDays(5),
            capacity = 20
        });
        createEvRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var evBody = await createEvRes.Content.ReadFromJsonAsync<JsonElement>();
        var eventId = evBody.GetProperty("id").GetGuid();

        var first = await _member.PostAsync($"/api/events/{eventId}/register", null);
        first.StatusCode.Should().Be(HttpStatusCode.Created);

        var duplicate = await _member.PostAsync($"/api/events/{eventId}/register", null);
        duplicate.StatusCode.Should().Be(HttpStatusCode.Conflict);
        duplicate.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");
    }

    [Fact]
    public async Task Registration_ConfirmThenList_AdminSeesConfirmed()
    {
        var clubs = await _admin.GetFromJsonAsync<JsonElement>("/api/clubs");
        var clubId = clubs[0].GetProperty("id").GetGuid();

        var createEvRes = await _admin.PostAsJsonAsync("/api/events", new
        {
            name = "Sự kiện Test Xác Nhận",
            clubId,
            location = "Phòng 102",
            startTime = DateTime.UtcNow.AddDays(6),
            capacity = 20
        });
        createEvRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var eventId = (await createEvRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        var regRes = await _member.PostAsync($"/api/events/{eventId}/register", null);
        regRes.StatusCode.Should().Be(HttpStatusCode.Created);
        var regId = (await regRes.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("registrationId").GetGuid();

        var confirmRes = await _admin.PostAsync($"/api/registrations/{regId}/confirm", null);
        confirmRes.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await _admin.GetFromJsonAsync<JsonElement>($"/api/events/{eventId}/registrations");
        list.GetArrayLength().Should().Be(1);
        list[0].GetProperty("status").GetString().Should().Be("Confirmed");
    }
}