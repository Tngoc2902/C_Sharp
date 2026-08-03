using WebApplication1.Application.Interfaces;

namespace WebApplication1.Domain.Entities
{
    public class ProductionItem : IEntityWithTime
    {
        public readonly record struct Id
        {

            public Id(long value)
            {
                Value = value;
            }

            public long Value { get; }
        }

        public Id ProductionItemId { get; private set; }

        public string ProductCode { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int ContactId { get; set; }

        public Guid ProductionOrderId { get; set; }

        public ProductionOrder? ProductionOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpDateAt { get; set; }

        internal List<ProductionItemAsset> AssetsInternal { get; set; } = new List<ProductionItemAsset>();
        public void AddAsset(Asset asset, AssetType assetType,
            AssetContentType assetContentType = AssetContentType.General)
        {
            if (asset.AssetId.Value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(asset), "Asset ID must be 0 or greater");
            }

            var productionItemAsset = new ProductionItemAsset
            {
                AssetId = asset.AssetId,
                AssetType = assetType,
                AssetContentType = assetContentType,
            };
            if (asset.AssetId.Value == 0)
            {
                productionItemAsset.Asset = asset;
            }

            AssetsInternal.Add(productionItemAsset);
        }
    }
}
