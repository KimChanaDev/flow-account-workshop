namespace FlowAccountWorkshop.Models.Response;

public class UpdatePriceResponse
{
    public int successCount { get; set; }
    public int failedCount { get; set; }
    public List<int> successProductIds { get; set; } = [];
    public List<int> failedProductIds { get; set; } = [];
}