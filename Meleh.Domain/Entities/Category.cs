using System.Text.Json.Serialization;

namespace Meleh.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NormalizedName { get; set; } = string.Empty;
        [JsonIgnore]
        public List<Building> Buildings { get; set; } = new();
    }
}
