using Puffix.Rest;

namespace DataGenerator.Infra;

public interface IHolidayApiQueryInformation : IQueryInformation<IHolidayApiToken>
{
    public static IDictionary<string, IEnumerable<string>> EmptyHeaders = new Dictionary<string, IEnumerable<string>>();

    public static IDictionary<string, string> EmptyQueryParameters = new Dictionary<string, string>();
}