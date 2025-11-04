namespace UnityARNavigatorAPI.Models
{
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("edges")]
    public class Edge
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("source_node_id")]
        public int SourceNodeId { get; set; }
        [Column("target_node_id")]
        public int TargetNodeId { get; set; }
        [Column("cost")]
        public float Cost { get; set; }
    }
}
