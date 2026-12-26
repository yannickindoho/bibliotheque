using System.Net;
using System.Net.Http.Json;

namespace Bibliotheque.Tests;

public class BooksApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task GetById_LivreInexistant_Renvoie404()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/books/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("", null)]
    [InlineData("Dune", 8)]
    public async Task Create_DonneeInvalide_Renvoie400(string title, int? rating)
    {
        var client = factory.CreateClient();
        var request = new { title, author = "Frank Herbert", isRead = true, rating };

        var response = await client.PostAsJsonAsync("/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_LivreEnDouble_Renvoie409()
    {
        var client = factory.CreateClient();
        var first = new { title = "Fondation", author = "Isaac Asimov" };
        var second = new { title = "  FONDATION ", author = "isaac asimov" };

        var firstResponse = await client.PostAsJsonAsync("/books", first);
        var secondResponse = await client.PostAsJsonAsync("/books", second);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }
}