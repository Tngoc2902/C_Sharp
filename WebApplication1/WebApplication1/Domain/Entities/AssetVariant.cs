using WebApplication1.Application.Interfaces;

namespace WebApplication1.Domain.Entities
{
    public class AssetVariant : IEntityWithTime
    {
        public readonly record struct Id
        {
            public Id(long value)
            {
                Value = value;
            }
            public long Value { get; }
            public static implicit operator long(Id id) => id.Value;
            public static implicit operator Id(long value) => new Id(value);
            public static implicit operator Id(int id) => new Id(id);
        }
        public Id AssetVariantId { get; set; }

        public AssetVariantType AssetVariantType { get; set; }

        public long FileId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpDateAt { get; set; }
    }
}
