using ClosedXML.Excel;
using domain.Wrapper;
using FuzzyMatch.Model.Response;
using Newtonsoft.Json;

namespace FuzzyMatch.Service
{
    public class AppWorker
    {
        private readonly fuzzyMatchScore _fuzzyMatchScore;
        public AppWorker(fuzzyMatchScore fuzzyMatchScore)
        {
            _fuzzyMatchScore = fuzzyMatchScore;
        }

        public void Worker()
        {
            #region
            string filePath = @".\file.xlsx"; //change according to your system path
            string outputFilePath = @"D:\\penny_name_fuzzy_score_output.xlsx";

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1); // First sheet

                var rows = worksheet.RangeUsed().RowsUsed();
                bool skipHeader = true;

                foreach (var row in rows)
                {
                    if (skipHeader) // skip the header
                    {
                        // Write header for the new column
                        row.Cell(4).Value = "FUZZY SCORE";
                        row.Cell(5).Value = "FUZZE 1st NAME";
                        row.Cell(6).Value = "FUZZY 2nd NAME";
                        row.Cell(7).Value = "FUZZY REASON";
                        skipHeader = false;
                        continue;
                    }

                    string request_id = Guid.NewGuid().ToString();
                    string name1 = row.Cell(1).GetString().Trim();
                    string name2 = row.Cell(2).GetString().Trim();

                    fuzzyMatchResponse result = _fuzzyMatchScore.fuzzyScore(request_id, name1, name2);
                    string log = JsonConvert.SerializeObject(result.log);

                    // Write to next column (Column C)
                    row.Cell(4).Value = Math.Round(result.final_score);
                    row.Cell(5).Value = name1;
                    row.Cell(6).Value = name2;
                    row.Cell(7).Value = log;
                }

                // Save changes back to the file
                workbook.SaveAs(outputFilePath);
            }
            #endregion
        }
    }
}
