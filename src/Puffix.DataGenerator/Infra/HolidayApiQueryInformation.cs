using Puffix.Rest;

namespace DataGenerator.Infra;

public class HolidayApiQueryInformation(HttpMethod httpMethod, IHolidayApiToken? token, IDictionary<string, IEnumerable<string>> headers, string baseUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent) :
    QueryInformation<IHolidayApiToken>(httpMethod, token, headers, baseUri, queryPath, queryParameters, queryContent),
    IHolidayApiQueryInformation
{
    public static IHolidayApiQueryInformation CreateNewQuery(IHolidayApiToken token, HttpMethod httpMethod, IDictionary<string, IEnumerable<string>> headers, string apiUri, string queryPath, IDictionary<string, string> queryParameters, IQueryContent queryContent)
    {
        return new HolidayApiQueryInformation(httpMethod, token, headers, apiUri, queryPath, queryParameters, queryContent);
    }
}
