using FuzzyMatch.Model.Response;
using System.Data;

namespace FuzzyMatch.Interface
{
    public interface ICommon
    {
        DataTable fetchNormalizedNameAsync();
        void saveFuzzyMatchLogAsync(string request_id, fuzzyMatchResponse fuzzy_match_response, string serialize_result_log);
    }
}
