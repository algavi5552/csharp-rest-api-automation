using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RestApiAutomation.Tests.Models;

namespace RestApiAutomation.Tests;

[TestFixture]
public class UserApiTests
{
    private ApiClient _apiClient = null!;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    [SetUp]
    public void SetUp()
    {
        _apiClient = new ApiClient(
            ConfigurationManager.BaseUrl,
            ConfigurationManager.Token);
    }

    [TearDown]
    public void TearDown()
    {
        _apiClient?.Dispose();
    }

    [TestCase(1, "Leanne Graham")]
    [TestCase(2, "Ervin Howell")]
    [TestCase(3, "Clementine Bauch")]
    public async Task GetUserById_ShouldReturnExpectedUser(
        int userId,
        string expectedName)
    {
        using var response = await _apiClient.GetAsync($"/users/{userId}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var user = await response.Content.ReadFromJsonAsync<User>(JsonOptions);

        Assert.That(user, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(user!.Id, Is.EqualTo(userId));
            Assert.That(user.Name, Is.EqualTo(expectedName));
        });
    }

    [Test]
    public async Task GetUserById_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        using var response = await _apiClient.GetAsync("/users/999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
