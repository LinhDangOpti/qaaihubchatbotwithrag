using System.Collections.Generic;
using System.Text;
using EnumsNET;
using EPiServer.Core;
using Ericsson.Core.Services.ContentsUpdate.Models.Bases;

namespace Ericsson.Core.Services.ContentsUpdate.Models.UpdateResults;

public class UpdatePropInfo
{
    [Newtonsoft.Json.JsonIgnore] public object? UpdateValue { get; set; }

    public string PropertyName { get; set; }

    public int TotalChanges { get; set; }

    public bool HasChanges => TotalChanges > 0;

    [Newtonsoft.Json.JsonIgnore] public IContent OriginalContent { get; set; }

    public string Message { get; set; }

    public UpdateStatus Status { get; set; }

    public StringBuilder GetInfo()
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.AppendLine(
            $" - Property Name: {PropertyName}");
        stringBuilder.AppendLine($"    - Total changes: {TotalChanges}");
        stringBuilder.AppendLine($"    - Status: {Status.AsString()}");
        if (string.IsNullOrEmpty(Message))
        {
            return stringBuilder;
        }

        stringBuilder.AppendLine($"    - Message: {Message}");

        return stringBuilder;
    }

    public override string ToString()
    {
        var stringBuilder = GetInfo();
        return stringBuilder.ToString();
    }
}

public class UpdatePropertyListInfo : UpdatePropInfo
{
    public List<UpdatePropInfo> Properties { get; set; }

    public override string ToString()
    {
        var stringBuilder = GetInfo();
        stringBuilder.AppendLine($"     - Properties information {Properties.Count} change(s): ");
        foreach (var prop in Properties)
        {
            var propBuilder = prop.GetInfo();
            var propStr = propBuilder.ToString();
            foreach (var s in propStr.Split("\r\n"))
            {
                stringBuilder.AppendLine($"      {s}");
            }
        }

        return stringBuilder.ToString();
    }
}