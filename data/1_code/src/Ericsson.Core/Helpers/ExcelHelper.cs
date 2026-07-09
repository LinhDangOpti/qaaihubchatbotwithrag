using System;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EPiServer.Core;
using Ericsson.Core.Models.Blocks;
using Ericsson.Core.Models.ViewModels.Blocks.Chart;
using HtmlAgilityPack;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;

namespace Ericsson.Core.Helpers;

public class ExcelHelper
{
    /// <summary>
    /// Exports the data set to Excel file (each data table in the set will became a worksheet).
    /// </summary>
    /// <param name="ds">The data set.</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public static MemoryStream ExportDataSet(DataSet ds, CancellationToken cancellationToken = default)
    {
        try
        {
            var stream = new MemoryStream();
            using (var workbook = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookPart = workbook.AddWorkbookPart();
                workbook.WorkbookPart.Workbook = new Workbook
                {
                    Sheets = new Sheets()
                };
                cancellationToken.ThrowIfCancellationRequested();
                // Add style to workbook
                var stylesheet = CreateStylesheet();
                var stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = stylesheet;
                stylePart.Stylesheet.Save();

                foreach (DataTable table in ds.Tables)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var sheetPart = workbook.WorkbookPart.AddNewPart<WorksheetPart>();
                    var workSheet = new Worksheet();

                    // Prepare the columns for the worksheet
                    var columns = new Columns();
                    for (var i = 0; i < table.Columns.Count; i++)
                    {
                        columns.Append(new Column
                        {
                            CustomWidth = true, Width = 30,
                            Min = UInt32Value.FromUInt32(uint.Parse((i + 1).ToString())),
                            Max = UInt32Value.FromUInt32(uint.Parse((i + 1).ToString()))
                        });
                    }

                    workSheet.Append(columns);

                    // Prepare the sheet data
                    var sheetData = new SheetData();
                    workSheet.Append(sheetData);
                    sheetPart.Worksheet = workSheet;

                    var sheets = workbook.WorkbookPart.Workbook.GetFirstChild<Sheets>();
                    var relationshipId = workbook.WorkbookPart.GetIdOfPart(sheetPart);

                    uint sheetId = 1;
                    if (sheets.Elements<Sheet>().Any())
                    {
                        sheetId = sheets.Elements<Sheet>().Select(s => s.SheetId.Value).Max() + 1;
                    }

                    var sheet = new Sheet { Id = relationshipId, SheetId = sheetId, Name = string.IsNullOrWhiteSpace(table.TableName) ? "Sheet_1" : table.TableName };
                    sheets.Append(sheet);

                    // Prepare header cells
                    var headerRow = new Row();
                    foreach (DataColumn column in table.Columns)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        var cell = new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(column.ColumnName),
                            StyleIndex = 1U
                        };
                        headerRow.AppendChild(cell);
                    }

                    // Append header row
                    sheetData.AppendChild(headerRow);

                    // Prepare the data rows
                    foreach (DataRow dsrow in table.Rows)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        var newRow = new Row();
                        foreach (DataColumn col in table.Columns)
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            var cellValue = dsrow[col.ColumnName];
                            var isNumeric = int.TryParse(cellValue.ToString(), out var intValue);
                            var cell = new Cell
                            {
                                DataType = isNumeric ? CellValues.Number : CellValues.String,
                                CellValue = new CellValue(cellValue.ToString()),
                                StyleIndex = isNumeric ? 2U : 0U
                            };
                            newRow.AppendChild(cell);
                        }

                        sheetData.AppendChild(newRow);
                    }
                }
            }

            // Seek stream to beginning
            stream.Seek(0, SeekOrigin.Begin);

            return stream;
        }
        catch (OperationCanceledException e)
        {
            return default;
        }
        
    }

    /// <summary>
    /// Creates the stylesheet (only for the header cell with bold font 12 & numeric fields).
    /// </summary>
    /// <returns></returns>
    private static Stylesheet CreateStylesheet()
    {
        var fonts = new Fonts(
            new Font( // Index 0 - default
                new FontSize { Val = 10 }
            ),
            new Font( // Index 1 - header
                new FontSize { Val = 12 },
                new Bold(),
                new Color { Rgb = "000000" }
            ));

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }) // Index 0 - default
        );

        var borders = new Borders(
            new Border() // index 0 default
        );

        //number formats
        var numericFormats = new NumberingFormats();
        var intFormat = new NumberingFormat
        {
            NumberFormatId = 0U,
            FormatCode = StringValue.FromString("0")
        };
        numericFormats.Append(intFormat);
        numericFormats.Count = UInt32Value.FromUInt32((uint)numericFormats.ChildElements.Count);

        var cellFormats = new CellFormats(
            new CellFormat(), // default
            new CellFormat { FontId = 1, FillId = 0, BorderId = 0, ApplyFill = true }, // header
            new CellFormat
            {
                FontId = 0, FillId = 0, BorderId = 0, ApplyFill = true, ApplyNumberFormat = true, NumberFormatId = 0
            } // number
        );

        var styleSheet = new Stylesheet(numericFormats, fonts, fills, borders, cellFormats);

        return styleSheet;
    }

    public static GraphData ConvertTableToGraphData(string htmlTable, IContent content)
    {
        switch (content)
        {
            case BarChartBlock:
                return ConvertTableToBarChartData(htmlTable);
            case LineChartBlock:
            case AreaChartBlock:
                return ConvertTableToChartData(htmlTable);
            case DonutChartBlock:
                return ConvertTableToDonutChartData(htmlTable);
            case BubbleChartBlock:
                return ConvertTableToBubbleChartData(htmlTable);
            default:
                return null;
        }
    }

    private static GraphData ConvertTableToBubbleChartData(string htmlTable)
    {
        try
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlTable);

            var data = new BubbleGraphData
            {
                Common = new List<string>(),
                Series = new List<BubbleGraphSeries>()
            };

            var tableNode = doc.DocumentNode.SelectSingleNode("//table");

            if (tableNode == null)
                return null;

            //Get series's name only then we need to skip the first row
            var previousColumnNo = 0;
            foreach (var row in doc.DocumentNode.SelectNodes("//table//tr").Skip(1))
            {
                //in case cell merged only the first row contains name cell, duplicate series name as a new item and merge value later
                if (row.SelectNodes("td").Count < previousColumnNo)
                {
                    var lastSeries = data.Series.Last();
                    data.Series.Add(new BubbleGraphSeries
                    {
                        Name = lastSeries.Name,
                        Values = lastSeries.Values,
                        Color = lastSeries.Color
                    });
                    continue;
                }

                previousColumnNo = row.SelectNodes("td").Count;

                var series = new BubbleGraphSeries();

                var seriesNode = row.SelectSingleNode("td");
                var colorNode = seriesNode.SelectSingleNode("span");

                if (colorNode != null)
                {
                    series.Name = StringHelpers.StripHTML(colorNode.InnerText).Trim();

                    if (colorNode.HasAttributes && !string.IsNullOrEmpty(colorNode.Attributes["style"].Value))
                    {
                        var styles = colorNode.Attributes["style"].Value.Split(';');

                        if (styles.Any())
                        {
                            series.Color = styles.FirstOrDefault(i => i.Contains("color"))?
                                .Split(':')[1]
                                .Trim();
                        }
                    }
                }
                else
                {
                    series.Name = StringHelpers.StripHTML(seriesNode.InnerText).Trim();
                }

                data.Series.Add(series);
            }

            //Get name of series value
            var firstRow = doc.DocumentNode.SelectSingleNode("//table//tr");
            var headerNodes = firstRow.SelectNodes("td");

            //first cell is always empty, so skip it
            foreach (var header in headerNodes.Skip(1))
            {
                foreach (var series in data.Series)
                {
                    series.Values ??= new List<BubbleGraphValue>();

                    series.Values.Add(new BubbleGraphValue
                        { Name = StringHelpers.StripHTML(header.InnerText).Trim() });
                }
            }

            //Get x, y and r for series value, so skip the first row
            var index = 0;
            foreach (var row in doc.DocumentNode.SelectNodes("//table//tr").Skip(1))
            {
                //In group row case, we don't need to skip the first column.
                var valueColumns =
                    double.TryParse(StringHelpers.StripHTML(row.SelectSingleNode("td").InnerText).Trim(),
                        out var isNumberCell)
                        ? row.SelectNodes("td")
                        : row.SelectNodes("td").Skip(1);

                var listNumber = new Queue<double?>();
                foreach (var col in valueColumns)
                {
                    var innerText = StringHelpers.StripHTML(col.InnerText).Trim();

                    if (double.TryParse(innerText, out var result))
                    {
                        listNumber.Enqueue(double.Parse(innerText));
                    }
                    else
                    {
                        listNumber.Enqueue(null);
                    }
                }

                var series = data.Series[index];

                var rowIndex = 0;

                // Editors can enter data for X and Y only (without R). In this case the chart will be a scatter plot.
                // If X, Y and R are available, it's a bubble chart
                // If only X and Y are available, it's a scatter plot
                var isScatterPlotData = listNumber.Count / series.Values.Count == 2;

                while (rowIndex < series.Values.Count)
                {
                    if (isScatterPlotData)
                    {
                        if (listNumber.Count < 2)
                            break;

                        series.Values[rowIndex].X = listNumber.Dequeue();
                        series.Values[rowIndex].Y = listNumber.Dequeue();
                    }
                    else
                    {
                        if (listNumber.Count < 3)
                            break;

                        series.Values[rowIndex].X = listNumber.Dequeue();
                        series.Values[rowIndex].Y = listNumber.Dequeue();
                        series.Values[rowIndex].R = listNumber.Dequeue();
                    }

                    rowIndex++;
                }

                index++;
            }

            var isCellMergedCase = data.Series.GroupBy(x => x.Name)
                .Any(g => g.Count() > 1);

            if (!isCellMergedCase) return data;

            //In case cell merged, we need to group series value by series name
            var seriesNameGroups = data.Series
                .GroupBy(x => x.Name)
                .Select(y => new { y.Key, GraphSeries = y.ToList() })
                .ToList();

            var cellMergedData = new BubbleGraphData
            {
                Series = new List<BubbleGraphSeries>()
            };

            foreach (var group in seriesNameGroups)
            {
                var series = new BubbleGraphSeries
                {
                    Name = group.Key,
                    Color = group.GraphSeries.FirstOrDefault(i => i.Name.Equals(group.Key))?.Color,
                    Values = new List<BubbleGraphValue>()
                };

                foreach (var seriesItem in group.GraphSeries)
                {
                    series.Values.AddRange(seriesItem.Values);
                }

                cellMergedData.Series.Add(series);
            }

            return cellMergedData;
        }
        catch (Exception e)
        {
            return null;
        }
    }

    private static GraphData ConvertTableToChartData(string htmlTable)
    {
        try
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlTable);

            var data = new GraphData
            {
                Common = [],
                Series = [],
            };

            var tableNode = doc.DocumentNode.SelectSingleNode("//table");

            if (tableNode == null)
                return null;

            int rowIndex = 0, colIndex = 0;

            foreach (var row in doc.DocumentNode.SelectNodes("//table//tr"))
            {
                GraphSeries series = new GraphSeries
                {
                    Values = []
                };

                foreach (var col in row.SelectNodes("td"))
                {
                    if (rowIndex == 0)
                    {
                        if (colIndex != 0)
                        {
                            if (!string.IsNullOrEmpty(col.InnerText) && !col.InnerText.Equals("&nbsp;"))
                            {
                                data.Common.Add(StringHelpers.StripHTML(col.InnerText).Trim());
                            }
                        }
                    }
                    else
                    {
                        if (colIndex == 0)
                        {
                            var span = col.SelectSingleNode("span");
                            if (span != null)
                            {
                                series.Name = StringHelpers.StripHTML(span.InnerText).Trim();

                                if (span.HasAttributes && !string.IsNullOrEmpty(span.Attributes["style"].Value))
                                {
                                    var styles = span.Attributes["style"].Value.Split(';');

                                    if (styles.Any())
                                    {
                                        series.Color = styles.FirstOrDefault(i => i.Contains("color"))?
                                            .Split(':')[1]
                                            .Trim();
                                    }
                                }
                            }
                            else
                            {
                                series.Name = StringHelpers.StripHTML(col.InnerText).Trim();
                            }
                        }
                        else
                        {
                            if (double.TryParse(StringHelpers.StripHTML(col.InnerText).Trim(), out var chartValue))
                            {
                                series.Values.Add(chartValue);
                            }
                        }
                    }

                    colIndex++;
                }

                if (!string.IsNullOrEmpty(series.Name) && series.Values.Any())
                {
                    data.Series.Add(series);
                }

                rowIndex++;
                colIndex = 0;
            }

            return data;
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    private static GraphData ConvertTableToBarChartData(string htmlTable)
    {
        try
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlTable);

            var data = new BarGraphData
            {
                Common = [],
                Series = [],
            };

            var tableNode = doc.DocumentNode.SelectSingleNode("//table");

            if (tableNode == null)
                return null;

            int rowIndex = 0, colIndex = 0;

            foreach (var row in doc.DocumentNode.SelectNodes("//table//tr"))
            {
                var series = new BarGraphSeries
                {
                    Values = []
                };

                foreach (var col in row.SelectNodes("td"))
                {
                    if (rowIndex == 0)
                    {
                        if (colIndex != 0)
                        {
                            data.Common.Add(StringHelpers.StripHTML(col.InnerText).Trim());
                        }
                    }
                    else
                    {
                        if (colIndex == 0)
                        {
                            var span = col.SelectSingleNode("span");
                            if (span != null)
                            {
                                series.Name = StringHelpers.StripHTML(span.InnerText).Trim();

                                if (span.HasAttributes && !string.IsNullOrEmpty(span.Attributes["style"].Value))
                                {
                                    var styles = span.Attributes["style"].Value.Split(';');

                                    if (styles.Any())
                                    {
                                        series.Color = styles.FirstOrDefault(i => i.Contains("color"))?
                                            .Split(':')[1]
                                            .Trim();
                                    }
                                }
                            }
                            else
                            {
                                series.Name = StringHelpers.StripHTML(col.InnerText).Trim();
                            }
                        }
                        else
                        {
                            if (double.TryParse(StringHelpers.StripHTML(col.InnerText).Trim(), out var chartValue))
                            {
                                series.Values.Add(chartValue.ToString());
                            }
                            else
                            {
                                // In bar char block we allow empty column to create a gap between bar so when no data entered, we add zero to values
                                var cellValue = StringHelpers.StripHTML(col.InnerText).Trim();
                                series.Values.Add(cellValue.Contains('/') ? cellValue : "0");
                            }
                        }
                    }

                    colIndex++;
                }

                if (!string.IsNullOrEmpty(series.Name) && series.Values.Any())
                {
                    data.Series.Add(series);
                }

                rowIndex++;
                colIndex = 0;
            }

            return data;
        }
        catch (Exception ex)
        {
            return null;
        }
    }
    
    /// <summary>
    /// Convert data in html table format to graph data
    /// </summary>
    /// <param name="htmlTable">Input data in html table format</param>
    /// <returns></returns>
    private static GraphData ConvertTableToDonutChartData(string htmlTable)
    {
        try
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlTable);

            GraphData data = new GraphData
            {
                Common = new List<string>(),
                Series = new List<GraphSeries>(),
            };

            var tableNode = doc.DocumentNode.SelectSingleNode("//table");

            if (tableNode == null)
                return null;

            foreach (var row in doc.DocumentNode.SelectNodes("//table//tr"))
            {
                GraphSeries series = new GraphSeries
                {
                    Values = []
                };

                int colIndex = 0;

                foreach (var col in row.SelectNodes("td"))
                {
                    if (colIndex == 0)
                    {
                        var span = col.SelectSingleNode("span");
                        if (span != null)
                        {
                            series.Name = StringHelpers.StripHTML(span.InnerText).Trim();

                            if (span.HasAttributes && !string.IsNullOrEmpty(span.Attributes["style"].Value))
                            {
                                var styles = span.Attributes["style"].Value.Split(';');

                                if (styles.Any())
                                {
                                    series.Color = styles.FirstOrDefault(i => i.Contains("color"))?
                                        .Split(':')[1]
                                        .Trim();
                                }
                            }
                        }
                        else
                        {
                            series.Name = StringHelpers.StripHTML(col.InnerText).Trim();
                        }
                    }
                    else
                    {
                        if (double.TryParse(StringHelpers.StripHTML(col.InnerText).Trim(), out var chartValue))
                        {
                            series.Values.Add(chartValue);
                        }
                    }

                    colIndex++;
                }

                if (!string.IsNullOrEmpty(series.Name) && series.Values.Any())
                {
                    data.Series.Add(series);
                }
            }

            return data;
        }
        catch (Exception e)
        {
            return null;
        }
    }

    /// <summary>
    /// Exports the data table to Excel file.
    /// </summary>
    /// <param name="table">The data table.</param>
    /// <returns></returns>
    public static MemoryStream ExportDataTable(DataTable table)
    {
        var stream = new MemoryStream();
        using (var workbook = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
        {
            var workbookPart = workbook.AddWorkbookPart();
            if (workbook.WorkbookPart != null)
                workbook.WorkbookPart.Workbook = new Workbook
                {
                    Sheets = new Sheets()
                };

            // Add style to workbook
            var stylesheet = CreateStylesheet();
            var stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = stylesheet;
            stylePart.Stylesheet.Save();

            var sheetPart = workbook.WorkbookPart.AddNewPart<WorksheetPart>();
            var workSheet = new Worksheet();

            // Prepare the columns for the worksheet
            var columns = new Columns();
            for (var i = 0; i < table.Columns.Count; i++)
            {
                columns.Append(new Column
                {
                    CustomWidth = true,
                    Width = 30,
                    Min = UInt32Value.FromUInt32(uint.Parse((i + 1).ToString())),
                    Max = UInt32Value.FromUInt32(uint.Parse((i + 1).ToString()))
                });
            }

            workSheet.Append(columns);

            // Prepare the sheet data
            var sheetData = new SheetData();
            workSheet.Append(sheetData);
            sheetPart.Worksheet = workSheet;

            var sheets = workbook.WorkbookPart.Workbook.GetFirstChild<Sheets>();
            var relationshipId = workbook.WorkbookPart.GetIdOfPart(sheetPart);

            uint sheetId = 1;
            if (sheets != null && sheets.Elements<Sheet>().Any())
            {
                sheetId = sheets.Elements<Sheet>().Select(s => s.SheetId.Value).Max() + 1;
            }

            var sheet = new Sheet { Id = relationshipId, SheetId = sheetId, Name = string.IsNullOrWhiteSpace(table.TableName) ? "Sheet_1" : table.TableName };
            sheets?.Append(sheet);

            // Prepare header cells
            var headerRow = new Row();
            foreach (DataColumn column in table.Columns)
            {
                var cell = new Cell
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(column.ColumnName),
                    StyleIndex = 1U
                };
                headerRow.AppendChild(cell);
            }

            // Append header row
            sheetData.AppendChild(headerRow);

            // Prepare the data rows
            foreach (DataRow dsrow in table.Rows)
            {
                var newRow = new Row();
                foreach (DataColumn col in table.Columns)
                {
                    var cellValue = dsrow[col.ColumnName];
                    var isNumeric = int.TryParse(cellValue.ToString(), out var intValue);
                    var cell = new Cell
                    {
                        DataType = isNumeric ? CellValues.Number : CellValues.String,
                        CellValue = new CellValue(cellValue.ToString()),
                        StyleIndex = isNumeric ? 2U : 0U
                    };
                    newRow.AppendChild(cell);
                }

                sheetData.AppendChild(newRow);
            }
        }

        stream.Seek(0, SeekOrigin.Begin);

        return stream;
    }

    /// <summary>
    /// Import Excel file to DataTable
    /// </summary>
    /// <param name="stream">fileStream from excel file</param>
    /// <returns></returns>
    public static DataTable ImportExcelToDataTable(Stream stream)
    {
        using var workBook = SpreadsheetDocument.Open(stream, false);
        
        var wordBookPart = workBook.WorkbookPart;
        
        //Create a new DataTable.
        var dt = new DataTable();
        
        if (wordBookPart != null)
        {
            var worksheetPart = wordBookPart.WorksheetParts.First();
            var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();
            
            if (sheetData == null)
            {
                return dt;
            }
            
            var sheetRows = sheetData.Elements<Row>().ToList();

            if (!sheetRows.Any())
                return dt;
            
            // First row for column headers
            var headerRow = sheetRows.First();
            foreach (var cell in headerRow.Elements<Cell>())
            {
                var cellValue = GetCellValue(workBook, cell);
                dt.Columns.Add(cellValue);
            }
            
            // Data rows
            foreach (var row in sheetRows.Skip(1))
            {
                var dataRow = dt.NewRow();
                var cells = row.Elements<Cell>().ToList();
            
                for (var i = 0; i < cells.Count && i < dt.Columns.Count; i++)
                {
                    dataRow[i] = GetCellValue(workBook, cells[i]);
                }
            
                dt.Rows.Add(dataRow);
            }
        }
        
        return dt;
    }
    
    public static string GetCellValue(SpreadsheetDocument document, Cell cell)
    {
        if (document == null || cell.CellValue == null)
            return string.Empty;

        var value = cell.CellValue.InnerText;

        if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
        {
            return document.WorkbookPart.SharedStringTablePart.SharedStringTable
                .Elements<SharedStringItem>().ElementAt(int.Parse(value)).InnerText;
        }

        return value;
    }
}