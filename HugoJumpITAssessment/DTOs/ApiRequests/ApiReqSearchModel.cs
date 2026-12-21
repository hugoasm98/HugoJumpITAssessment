namespace HugoJumpITAssessment.DTOs.ApiRequests;

public class ApiReqSearchModel
{
    public string? Field { get; set; }
    public string? Value { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }

    public string? GetValueOf(string field)
    {
        if (Field == null || Value == null) return null;
        
        List<string> fieldSplit = [.. Field.Split("_")];
        List<string> valueSplit = [.. Value.Split("_")];
        int fieldInSplitIndex = fieldSplit.IndexOf(field);
        return fieldInSplitIndex > -1 ? valueSplit[fieldInSplitIndex] : null;
    }
}