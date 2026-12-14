
//using NUnit.Framework.Internal;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

[TestFixture]
public class UserApiTests
{
    private HttpClient Client { get; set; } = null!;

    [SetUp]
    public void SetUp()
    {
        Client = new HttpClient
        {
            BaseAddress = new Uri(BaseAddress)
        };
    }

    [TearDown]
    public void TearDown()
    {
        Client.Dispose();
    }

    private const string BaseAddress = "https://jsonplaceholder.typicode.com";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public int UserId { get; set; }
    }

    [TestCase(1, "Leanne Graham")]
    [TestCase(2, "Ervin Howell")]
    [TestCase(3, "Clementine Bauch")]
    public async Task GetUserById_ShouldReturnExpectedUser(
        int userId,
        string expectedName)
    {
        using var response = await Client.GetAsync("/users/{userId}");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var user = await response.Content.ReadFromJsonAsync<User>(JsonOptions);

        Assert.That(user, Is.Not.Null);
        Assert.That(user!.Id, Is.EqualTo(userId));
        Assert.That(user.Name, Is.EqualTo(expectedName));
    }

    [Test]
    public async Task GetUserById_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        using var response = await Client.GetAsync("/users/999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

        var body = await response.Content.ReadAsStringAsync();

        Assert.That(body, Is.EqualTo("{}"));
    }

    [Test]
    public async Task CreatePost_ShouldReturnCreatedPostWithExpectedData()
    {
        var postData = new
        {
            title = "My first API test",
            body = "Learning API automation with C#",
            userId = 1
        };

        using var response = await Client.PostAsJsonAsync(
            $"/posts",
            postData);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        Assert.That(
            response.Content.Headers.ContentType?.MediaType,
            Is.EqualTo("application/json"));

        var createdPost = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(createdPost, Is.Not.Null);
        Assert.That(createdPost!.Id, Is.GreaterThan(0));
        Assert.That(createdPost.Title, Is.EqualTo(postData.title));
        Assert.That(createdPost.Body, Is.EqualTo(postData.body));
        Assert.That(createdPost.UserId, Is.EqualTo(postData.userId));
    }

    [Test]
    public async Task CreatePost_WithInvalidData_ShouldStillReturnCreatedPost()
    {
        var postData = new
        {
            title = "",
            body = "Learning API automation with C#",
            userId = -1
        };

        using var response = await Client.PostAsJsonAsync(
            $"/posts",
            postData);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));

        var createdPost = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(createdPost, Is.Not.Null);
        Assert.That(createdPost!.Id, Is.GreaterThan(0));
        Assert.That(createdPost.Title, Is.EqualTo(postData.title));
        Assert.That(createdPost.Body, Is.EqualTo(postData.body));
        Assert.That(createdPost.UserId, Is.EqualTo(postData.userId));
    }

    [Test]
    public async Task GetPostsByUserId_ShouldReturnPostsSortedByIdAscending()
    {
        using var response = await Client.GetAsync(
            "/posts?userId=1&_sort=id&_order=asc");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(JsonOptions);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Has.Count.EqualTo(10));

        var actualPosts = posts!;

        foreach (var post in actualPosts)
        {
            Assert.That(post.UserId, Is.EqualTo(1));
        }

        for (int i = 1; i < actualPosts.Count; i++)
        {
            Assert.That(actualPosts[i].Id, Is.GreaterThan(actualPosts[i - 1].Id));
        }
    }

    [Test]
    public async Task GetPostsByNonExistingUserId_ShouldReturnEmptyList()
    {
        using var response = await Client.GetAsync(
            "/posts?userId=999");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(JsonOptions);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Is.Empty);
    }

    [Test]
    public async Task GetPostsByUserId_WithLimit_ShouldReturnLimitedNumberOfPosts()
    {
        using var response = await Client.GetAsync(
            "/posts?userId=1&_limit=3");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var posts = await response.Content.ReadFromJsonAsync<List<Post>>(JsonOptions);

        Assert.That(posts, Is.Not.Null);
        Assert.That(posts, Has.Count.EqualTo(3));

        var actualPosts = posts!;

        foreach (var post in actualPosts)
        {
            Assert.That(post.UserId, Is.EqualTo(1));
        }

        Assert.That(
            actualPosts.Select(post => post.Id).Distinct().Count(),
            Is.EqualTo(3));
    }

    [Test]
    public async Task GetPostById_ShouldReturnPostWithCorrectData()
    {
        using var response = await Client.GetAsync("/posts/1");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(1));
        Assert.That(post.UserId, Is.EqualTo(1));
        Assert.That(post.Title, Is.Not.Empty);
        Assert.That(post.Body, Is.Not.Empty);
    }

    [Test]
    public async Task GetPostById_WhenPostDoesNotExist_ShouldReturnNotFound()
    {
        using var response = await Client.GetAsync("/posts/999");
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        var body = await response.Content.ReadAsStringAsync();
        Assert.That(body, Is.EqualTo("{}"));
    }

    [Test]
    public async Task UpdatePostById_ShouldReturnUpdatedPostWithCorrectData()
    {
        var updatedPostData = new
        {
            id = 1,
            title = "Updated title",
            body = "Updated body using PUT request",
            userId = 1
        };

        using var response = await Client.PutAsJsonAsync("/posts/1", updatedPostData);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(updatedPostData.id));
        Assert.That(post.Title, Is.EqualTo(updatedPostData.title));
        Assert.That(post.Body, Is.EqualTo(updatedPostData.body));
        Assert.That(post.UserId, Is.EqualTo(updatedPostData.userId));
    }

    [Test]
    public async Task UpdatePostById_WhenPostDoesNotExist_ShouldReturnNotFound()
    {
        var updatedPostData = new
        {
            id = 999,
            title = "Updated title",
            body = "Updated body using PUT request",
            userId = 1
        };
        using var response = await Client.PutAsJsonAsync("/posts/999", updatedPostData);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        var post = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);
        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(0));
        Assert.That(post.Title, Is.EqualTo(string.Empty));
        Assert.That(post.Body, Is.EqualTo(string.Empty));
        Assert.That(post.UserId, Is.EqualTo(0));
    }

    [Test]
    public async Task PatchPostById_ShouldUpdateOnlySpecifiedField()
    {
        var patchData = new
        {
            title = "Patched title"
        };

        using var response = await Client.PatchAsJsonAsync("/posts/1", patchData);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await response.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Title, Is.EqualTo(patchData.title));
        Assert.That(post.Body, Is.Not.Empty);
        Assert.That(post.UserId, Is.EqualTo(1));
        Assert.That(post!.Id, Is.EqualTo(1));
    }

    [Test]
    public async Task DeletePostById_ShouldReturnSuccessStatusCode()
    {
        using var response = await Client.DeleteAsync("/posts/1");

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var body = await response.Content.ReadAsStringAsync();

        Assert.That(body, Is.EqualTo("{}"));

        using var getResponse = await Client.GetAsync("/posts/1");
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));

        var post = await getResponse.Content.ReadFromJsonAsync<Post>(JsonOptions);

        Assert.That(post, Is.Not.Null);
        Assert.That(post!.Id, Is.EqualTo(1));
    }
}