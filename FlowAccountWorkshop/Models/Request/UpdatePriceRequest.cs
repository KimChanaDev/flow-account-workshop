namespace FlowAccountWorkshop.Models.Request;

public class UpdatePriceRequest
{
    public int productId { get; set; }
    public decimal newPrice { get; set; }
}
