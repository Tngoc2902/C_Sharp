using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;

namespace WebApplication4.Models.ProductionSystem
{
    public class CreateProductionItemRequest
    {

        [Range(1, long.MaxValue)]
        public long ExternalId { get; set; }

        [Range(1, int.MaxValue)]
        public int ContactId { get; set; }

        [MinLength(0)]
        [MaxLength(512)]
        public string ProductionItemName { get; set; } = string.Empty;

        public string? CustomerComment { get; set; }

        public int[]? TemplateIds { get; set; }


        public long[] Files { get; set; } = Array.Empty<long>();


        public IReadOnlyDictionary<string, string> Metadata { get; set; } = ImmutableDictionary<string, string>.Empty;
    }


    public class CreateProductionItemResponse
    {

        public long ProductionItemId { get; set; }
    }
}
