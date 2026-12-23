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

    [Test]
    public void ApiClient_ShouldHaveAuthorizationHeader()
    {
        Assert.That(_apiClient.HasAuthorizationHeader(), Is.True);
    }

    [Test]
    public async Task GetAsync_ShouldSendBearerTokenInAuthorizationHeader()
    {
        // Arrange
        var handler = new TestHttpMessageHandler();

            Assert.That(
        ConfigurationManager.Token,
        Is.Not.Null.And.Not.Empty,
        "Token is missing from configuration");

        using var apiClient = new ApiClient(
            ConfigurationManager.BaseUrl,
            ConfigurationManager.Token,
            handler);

        // Act
        using var response = await apiClient.GetAsync("/users/1");

        // Assert
        Assert.That(
            handler.AuthorizationHeader,
            Is.EqualTo($"Bearer {ConfigurationManager.Token}"));
    }

    [Test]
    public async Task GetAsync_ShouldSendAcceptHeaderAsJson()
    {
        // Arrange
        var handler = new TestHttpMessageHandler();

        using var apiClient = new ApiClient(
            ConfigurationManager.BaseUrl,
            ConfigurationManager.Token,
            handler);

        // Act
        using var response = await apiClient.GetAsync("/users/1");

        // Assert
        Assert.That(
            handler.AcceptHeader,
            Is.EqualTo("application/json"));
    }
}
