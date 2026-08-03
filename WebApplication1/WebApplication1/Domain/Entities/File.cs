using WebApplication1.Application.Interfaces;

namespace WebApplication1.Domain.Entities
{
    public class File : IEntityWithTime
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

        public Id FileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        private string? LocalIp { get; set; }
        public string? FileKey { get; set; }
        public string? CacheFileKey { get; set; }
        public int? CacheId { get; set; }
        private long? FileLength { get; set; }
        private int? ContactId { get; set; }
        public FileStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpDateAt { get; set; }
    }
}
