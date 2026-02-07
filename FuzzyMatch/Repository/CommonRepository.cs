using FuzzyMatch.Interface;
using FuzzyMatch.Model.Response;
using System.Data;

namespace FuzzyMatch.Repository
{
    public class CommonRepository : ICommon
    {
        public CommonRepository()
        {
            
        }
        /// <summary>
        /// Fatch the normalize master data
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public DataTable fetchNormalizedNameAsync()
        {
            // ALIAS TABLE
            DataTable aliasTable = new DataTable();
            aliasTable.Columns.Add("normalize_type", typeof(string));
            aliasTable.Columns.Add("normalize_key", typeof(string));
            aliasTable.Columns.Add("normalize_value", typeof(string));

            //aliasTable.Rows.Add("mohd", "muhammad");
            //aliasTable.Rows.Add("mhd", "muhammad");
            //aliasTable.Rows.Add("mohommad", "muhammad");

            // Add rows
            aliasTable.Rows.Add("fullname","md", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "md.", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "mohd", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "mohd.", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "mohammad", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "mohammed", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "muhammad", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "mohammad", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "mohamed", "MUHAMMAD");
            aliasTable.Rows.Add("fullname", "muhammad", "MUHAMMAD");

            aliasTable.Rows.Add("fullname", "ahmed", "AHMAD");
            aliasTable.Rows.Add("fullname", "ahmad", "AHMAD");

            aliasTable.Rows.Add("fullname", "syed", "SAYYED");
            aliasTable.Rows.Add("fullname", "sayed", "SAYYED");
            aliasTable.Rows.Add("fullname", "saiyed", "SAYYED");

            aliasTable.Rows.Add("fullname", "yasir", "YASIR");
            aliasTable.Rows.Add("fullname", "yasser", "YASIR");

            aliasTable.Rows.Add("fullname", "yusuf", "YUSUF");
            aliasTable.Rows.Add("fullname", "yousuf", "YUSUF");

            aliasTable.Rows.Add("fullname", "ayesha", "AISHA");
            aliasTable.Rows.Add("fullname", "aisha", "AISHA");

            return aliasTable;
        }

        /// <summary>
        /// Store the fuzzy score in log table
        /// </summary>
        /// <param name="request_id"></param>
        /// <param name="fuzzy_match_response"></param>
        /// <param name="serialize_result_log"></param>
        /// <param name="is_verified"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public void saveFuzzyMatchLogAsync(string request_id, fuzzyMatchResponse fuzzy_match_response, string serialize_result_log)
        {
            return;
        }
    }
}
