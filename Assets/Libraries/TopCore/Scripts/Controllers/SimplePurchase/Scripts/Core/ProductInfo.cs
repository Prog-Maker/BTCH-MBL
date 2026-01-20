namespace TopCore.IAP
{
    /// <summary>
    ///     Store product information
    /// </summary>
    public class ProductInfo
    {
        public static ProductInfo empty => new();

        public string productId;
        public string productName;
        public ProductKind kind;
        public bool isAvailable;
        public string priceLable;
        public decimal price;
        public string currency;
    }
}