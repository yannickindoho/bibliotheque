using System.Net;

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
}