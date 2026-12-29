using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Assortvane.Application.Analyses.Requests;
using Assortvane.Application.Analyses.Responses;
using Assortvane.Application.Products.Responses;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Assortvane.Api.Tests;

public class ApiEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [TestDatabaseFact]
    public async Task DemoCatalogListsAmazonCandidatesAndOffers()
    {
        using var client = factory.CreateHttpsClient();
        var (candidate, offers) = await GetDemoCatalogAsync(client);

        Assert.Equal("Amazon", candidate.Marketplace);
        Assert.Equal(new[] { 39m, 42m, 45m }, offers.Select(offer => offer.ListedPrice).Order());
        Assert.All(offers, offer => Assert.Equal(candidate.Id, offer.CandidateId));
    }

    [TestDatabaseFact]
    public async Task OwnerCanCreateAndReopenAnalysisWhileOtherUsersCannotSeeIt()
    {
        using var owner = factory.CreateAuthenticatedClient();
        using var otherUser = factory.CreateAuthenticatedClient();
        var (candidate, offers) = await GetDemoCatalogAsync(owner);
        var request = new CreateAnalysisRequest(
            [new(candidate.Id, 20m, 0.15m, 5m, 1m, 0.20m, offers.Select(offer => offer.Id).ToArray())]);

        using var created = await owner.PostAsJsonAsync("/analyses", request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var receipt = await created.Content.ReadFromJsonAsync<ReportCreated>();
        Assert.NotNull(receipt);
        Assert.NotEqual(Guid.Empty, receipt.Id);
        var location = $"/analyses/{receipt.Id}";
        Assert.Equal(location, created.Headers.Location?.OriginalString);

        var reopened = await owner.GetFromJsonAsync<ReportResponse>(location);
        Assert.NotNull(reopened);
        Assert.Equal(receipt.Id, reopened.Id);
        var item = Assert.Single(reopened.Items);
        Assert.Equal(candidate.Id, item.CandidateId);
        Assert.Equal(20m, item.Terms.UnitCost);
        Assert.Equal(offers.Select(offer => offer.Id).Order(), item.ConfirmedOffers.Select(offer => offer.Id).Order());
        Assert.True(item.HasSufficientData);

        var ownerReports = await owner.GetFromJsonAsync<ReportResponse[]>("/analyses");
        Assert.Equal(receipt.Id, Assert.Single(ownerReports!).Id);
        using var unavailable = await otherUser.GetAsync(location);
        Assert.Equal(HttpStatusCode.NotFound, unavailable.StatusCode);
        var otherReports = await otherUser.GetFromJsonAsync<ReportResponse[]>("/analyses");
        Assert.Empty(otherReports!);
    }

    [Fact]
    public async Task AnalysisEndpointsRequireAuthentication()
    {
        using var client = factory.CreateHttpsClient();
        using var list = await client.GetAsync("/analyses");
        using var detail = await client.GetAsync($"/analyses/{Guid.NewGuid()}");
        using var create = await client.PostAsJsonAsync("/analyses", new CreateAnalysisRequest([]));

        Assert.Equal(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, detail.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, create.StatusCode);
    }

    [Theory]
    [InlineData("", "A JSON body is required.")]
    [InlineData("{", "The request contains missing or invalid values.")]
    [InlineData("{}", "The request contains missing or invalid values.")]
    public Task InvalidJsonReturnsProblemDetails(string json, string expectedDetail) =>
        AssertBadRequestAsync(json, expectedDetail);

    [TestDatabaseFact]
    public Task BusinessRuleViolationReturnsProblemDetails() =>
        AssertBadRequestAsync("{\"items\":[]}", "Select one to three distinct candidates.");

    private async Task AssertBadRequestAsync(string json, string expectedDetail)
    {
        using var client = factory.CreateAuthenticatedClient();
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await client.PostAsync("/analyses", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.Equal("Invalid request", problem.Title);
        Assert.Equal(expectedDetail, problem.Detail);
    }

    [Fact]
    public async Task SwaggerDocumentsHttpBearerAuthentication()
    {
        using var client = factory.CreateHttpsClient();
        using var ui = await client.GetAsync("/swagger/index.html");
        using var document = await client.GetFromJsonAsync<JsonDocument>("/swagger/v1/swagger.json");
        Assert.Equal(HttpStatusCode.OK, ui.StatusCode);
        Assert.NotNull(document);
        var bearer = document.RootElement.GetProperty("components")
            .GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("http", bearer.GetProperty("type").GetString());
        Assert.Equal("bearer", bearer.GetProperty("scheme").GetString());
    }

    private static async Task<(CandidateResponse Candidate, OfferResponse[] Offers)> GetDemoCatalogAsync(
        HttpClient client)
    {
        var candidates = await client.GetFromJsonAsync<CandidateResponse[]>("/candidates");
        var candidate = Assert.Single(candidates!, candidate => candidate.Asin == "DEMO000001");
        var offers = await client.GetFromJsonAsync<OfferResponse[]>($"/candidates/{candidate.Id}/offers");
        return (candidate, Assert.IsType<OfferResponse[]>(offers));
    }
}
