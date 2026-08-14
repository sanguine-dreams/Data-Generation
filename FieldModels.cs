using System.Collections.Generic;

// Data model matching the frontend structure
public class FieldGroup
{
    public string Category { get; set; } = "";
    public string Type { get; set; } = "";
    public List<string> Fields { get; set; } = new();
}

// DTOs for the generation endpoint
public class RequestData
{
    public List<FieldSelection> Fields { get; set; } = new();
    public int Count { get; set; }
}

public class FieldSelection
{
    public string Type { get; set; } = "";
    public string Field { get; set; } = "";
    // Optional custom column name supplied by the UI
    public string ColumnName { get; set; } = "";
}
