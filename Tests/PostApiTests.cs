using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RestApiAutomation.Tests.Models;
using RestApiAutomation.Tests.Models.Requests;

namespace RestApiAutomation.Tests;

[TestFixture]
public class PostApiTests
{
    private const int ExistingUserId = 1;
    private const int ExistingPostId = 1;
    private const int NonExistingId = 999;
    private const int ExpectedPostsPerUser = 10;
    private const int RequestedPostLimit = 3;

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

    [Test]
    public async Task CreatePost_ShouldReturnCreatedPostWithExpectedData()
    {
        var request = new CreatePostRequest
        {
            Title = "My first API test",
            Body = "Learning API automation with C#",
            UserId = ExistingUserId
        };

        using var response = await _apiClient.PostAsJsonAsync("/posts", request);

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(
                response.Content.Headers.ContentType?.MediaType,
                Is.EqualTo("application/json"));
        });

        var createdPost = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(createdPost, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(createdPost!.Id, Is.GreaterThan(0));
            Assert.That(createdPost.Title, Is.EqualTo(request.Title));
            Assert.That(createdPost.Body, Is.EqualTo(request.Body));
            Assert.That(createdPost.UserId, Is.EqualTo(request.UserId));
        });
    }

    [Test]
    public async Task CreatePost_WithInvalidData_ShouldStillReturnCreatedPostBecauseApiDoesNotValidate()
    {
        var request = new CreatePostRequest
        {
            Title = string.Empty,
            Body = "Learning API automation with C#",
            UserId = -1
        };

        using var response = await _apiClient.PostAsJsonAsync("/posts", request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var createdPost = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(createdPost, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(createdPost!.Id, Is.GreaterThan(0));
            Assert.That(createdPost.Title, Is.EqualTo(request.Title));
            Assert.That(createdPost.Body, Is.EqualTo(request.Body));
            Assert.That(createdPost.UserId, Is.EqualTo(request.UserId));
        });
    }

    [Test]
    public async Task GetPostsByUserId_ShouldReturnPostsSortedByIdAscending()
    {
        using var response = await _apiClient.GetAsync(
            $"/posts?userId={ExistingUserId}&_sort=id&_order=asc");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(JsonOptions);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Has.Count.EqualTo(ExpectedPostsPerUser));

        var actualPosts = posts!;

        foreach (var post in actualPosts)
        {
            Assert.That(post.UserId, Is.EqualTo(ExistingUserId));
        }

        for (var i = 1; i < actualPosts.Count; i++)
        {
            Assert.That(actualPosts[i].Id, Is.GreaterThan(actualPosts[i - 1].Id));
        }
    }

    [Test]
    public async Task GetPostsByNonExistingUserId_ShouldReturnEmptyList()
    {
        using var response = await _apiClient.GetAsync($"/posts?userId={NonExistingId}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(JsonOptions);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Is.Empty);
    }

    [Test]
    public async Task GetPostsByUserId_WithLimit_ShouldReturnLimitedNumberOfPosts()
    {
        using var response = await _apiClient.GetAsync(
            $"/posts?userId={ExistingUserId}&_limit={RequestedPostLimit}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(JsonOptions);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Has.Count.EqualTo(RequestedPostLimit));

        var actualPosts = posts!;

        foreach (var post in actualPosts)
        {
            Assert.That(post.UserId, Is.EqualTo(ExistingUserId));
        }

        Assert.That(
            actualPosts.Select(post => post.Id).Distinct().Count(),
            Is.EqualTo(RequestedPostLimit));
    }

    [Test]
    public async Task GetPostById_ShouldReturnPostWithCorrectData()
    {
        using var response = await _apiClient.GetAsync($"/posts/{ExistingPostId}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(post, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(post!.Id, Is.EqualTo(ExistingPostId));
            Assert.That(post.UserId, Is.EqualTo(ExistingUserId));
            Assert.That(post.Title, Is.Not.Empty);
            Assert.That(post.Body, Is.Not.Empty);
        });
    }

    [Test]
    public async Task GetPostById_WhenPostDoesNotExist_ShouldReturnNotFound()
    {
        using var response = await _apiClient.GetAsync($"/posts/{NonExistingId}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task UpdatePostById_ShouldReturnUpdatedPostWithCorrectData()
    {
        var request = new UpdatePostRequest
        {
            Id = ExistingPostId,
            Title = "Updated title",
            Body = "Updated body using PUT request",
            UserId = ExistingUserId
        };

        using var response = await _apiClient.PutAsJsonAsync(
            $"/posts/{ExistingPostId}",
            request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var updatedPost = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(updatedPost, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(updatedPost!.Id, Is.EqualTo(request.Id));
            Assert.That(updatedPost.Title, Is.EqualTo(request.Title));
            Assert.That(updatedPost.Body, Is.EqualTo(request.Body));
            Assert.That(updatedPost.UserId, Is.EqualTo(request.UserId));
        });
    }

    [Test]
    public async Task UpdatePostById_WhenPostDoesNotExist_ShouldReturnNotFound()
    {
        var request = new UpdatePostRequest
        {
            Id = NonExistingId,
            Title = "Updated title",
            Body = "Updated body using PUT request",
            UserId = ExistingUserId
        };

        using var response = await _apiClient.PutAsJsonAsync(
            $"/posts/{NonExistingId}",
            request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task PatchPostById_ShouldUpdateOnlySpecifiedField()
    {
        var request = new PatchPostRequest
        {
            Title = "Patched title"
        };

        using var response = await _apiClient.PatchAsJsonAsync(
            $"/posts/{ExistingPostId}",
            request);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var updatedPost = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(updatedPost, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(updatedPost!.Id, Is.EqualTo(ExistingPostId));
            Assert.That(updatedPost.Title, Is.EqualTo(request.Title));
            Assert.That(updatedPost.Body, Is.Not.Empty);
            Assert.That(updatedPost.UserId, Is.EqualTo(ExistingUserId));
        });
    }

    [Test]
    public async Task DeletePostById_ShouldReturnSuccessButNotPersistDeletion()
    {
        using var deleteResponse = await _apiClient.DeleteAsync($"/posts/{ExistingPostId}");

        Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        // JSONPlaceholder simulates DELETE but does not persist changes.
        using var getResponse = await _apiClient.GetAsync($"/posts/{ExistingPostId}");

        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await getResponse.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(ExistingPostId));
    }
}
