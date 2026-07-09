using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Ericsson.Core.Helpers
{
    /// <summary>
    /// Helper to export data to CSV string.
    /// </summary>
    public class CsvHelper
    {
        /// <summary>
        /// Converts DataTable to CSV string.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <returns></returns>
        public static string ConvertDataTableToCsvString(DataTable dataTable)
        {
            var sb = new StringBuilder();

            var columnNames = dataTable.Columns.Cast<DataColumn>().
                Select(column => column.ColumnName);
            sb.AppendLine(string.Join(",", columnNames.Select(name => $"\"{name}\"")));

            foreach (DataRow row in dataTable.Rows)
            {
                sb.AppendLine(string.Join(",", row.ItemArray.Select(val => $"\"{val}\"")));
            }

            return sb.ToString();
        }

        public static DataTable ConvertCsvStreamToDataTable(StreamReader sr)
        {
            var headers = sr.ReadLine().Split(',');
            var dt = new DataTable();
            foreach (var header in headers)
            {
                dt.Columns.Add(header);
            }

            while (!sr.EndOfStream)
            {
                var rows = Regex.Split(sr.ReadLine(), ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");
                var dr = dt.NewRow();
                for (var i = 0; i < headers.Length; i++)
                {
                    dr[i] = rows[i];
                }

                dt.Rows.Add(dr);
            }

            return dt;
        }
    }
}
