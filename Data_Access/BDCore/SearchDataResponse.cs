namespace APPCORE;

public class PaginatedDataResponse
{
    public int Page { get; set; }
    public int Count { get; set; }
    public object Data { get; set; }
}