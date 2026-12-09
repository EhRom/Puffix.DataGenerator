using Puffix.Rest;

namespace DataGenerator.Infra;

public class HolidayApiHttpRepository(IHttpClientFactory httpClientFactory) :
    RestHttpRepository<IHolidayApiQueryInformation, IHolidayApiToken>(httpClientFactory),
    IHolidayApiHttpRepository
{
    protected override string? HttpClientName => GetType().AssemblyQualifiedName ?? string.Empty;

    public IHolidayApiQueryInformation BuildQuery(HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return HolidayApiQueryInformation.CreateNewQuery(default, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }

    public override IHolidayApiQueryInformation BuildQuery(IHolidayApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return HolidayApiQueryInformation.CreateNewQuery(token, httpMethod, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}
