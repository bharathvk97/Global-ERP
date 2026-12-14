namespace GlobalErp.Web.Services;

public static class RowParser
{
    public static List<Dictionary<string, object?>> Parse(IReadOnlyList<object> raw)
    {
        var list = new List<Dictionary<string, object?>>();
        foreach (var item in raw)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(item);
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var dict = new Dictionary<string, object?>();
            foreach (var prop in doc.RootElement.EnumerateObject())
                dict[prop.Name] = prop.Value.ValueKind == System.Text.Json.JsonValueKind.Null ? null : prop.Value.ToString();
            list.Add(dict);
        }
        return list;
    }
}
