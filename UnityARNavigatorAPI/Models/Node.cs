

namespace UnityARNavigatorAPI.Models
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("nodes")]
    public class Node
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("lat")]
        public double Lat { get; set; }

        [Column("lng")]
        public double Lng { get; set; }

        [Column("alt")]
        public double? Alt { get; set; }

        [Column("sign")]
        public string? Sign { get; set; }
    }
}
