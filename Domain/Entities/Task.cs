using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Domain.Entities
{
    [Table("Tasks")]
    public class Task
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [MaxLength(1000)]
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 5)]
        [JsonPropertyName("priority")]
        public int Priority { get; set; }

        [Required]
        [Column(TypeName = "datetime2")]
        [JsonPropertyName("start_date")]
        public DateTime StartDate { get; set; } 

        [Column(TypeName = "datetime2")]
        [JsonPropertyName("end_date")]
        public DateTime? EndDate { get; set; }

        [Required]
        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey(nameof(State))]
        [JsonPropertyName("state_id")]
        public int StateId { get; set; }

        [JsonPropertyName("state")]
        public TaskState State { get; set; }

        [Required]
        [ForeignKey(nameof(Type))]
        [JsonPropertyName("type_id")]
        public int TypeId { get; set; }

        [JsonPropertyName("type")]
        public TaskType Type { get; set; }

        [ForeignKey(nameof(Parent))]
        [JsonPropertyName("parent_id")]
        public int? ParentId { get; set; }

        [JsonPropertyName("parent")]
        public Task Parent { get; set; }

        [InverseProperty(nameof(Parent))]
        [JsonPropertyName("children")]
        public ICollection<Task> Children { get; set; } = new List<Task>();

        [Required]
        [Column(TypeName = "datetime2")]
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "datetime2")]
        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}