namespace WebApplication1.Domain.Entities
{
    public class ProductionItemAsset
    {

        public readonly record struct Id(long Value)
        {
            public long Value { get; } = Value;
        }


        public Id ProductionItemAssetId { get; set; }

        public AssetType AssetType { get; set; }

        public AssetContentType AssetContentType { get; set; }

        public ProductionItem.Id ProductionItemId { get; set; }

        public ProductionItem? ProductionItem { get; set; }

        public Asset.Id AssetId { get; set; }

        public int? TemplateId { get; set; }
        public Asset? Asset { get; set; }
    }
}
