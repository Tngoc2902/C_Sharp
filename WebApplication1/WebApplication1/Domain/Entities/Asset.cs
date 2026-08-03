using WebApplication1.Application.Interfaces;

namespace WebApplication1.Domain.Entities
{
    public class Asset : IEntityWithTime
    {
        public readonly record struct Id
        {
            public Id (long value)
            {
                Value = value;
            }
            public long Value { get; }
        }

        public Id AssetId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public File.Id FileId { get; set; }
        public File? File { get; set; }
        public string? ContentType { get; set; }
        internal List<AssetVariant> AssetVariantsInternal { get; set; } = new List<AssetVariant>();
        public IReadOnlyList<AssetVariant> AssetVariants => AssetVariantsInternal;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpDateAt { get; set; }
        public void AddVariant(AssetVariant assetVariant) => AssetVariantsInternal.Add(assetVariant);


    }
}
