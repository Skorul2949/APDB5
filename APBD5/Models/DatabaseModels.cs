using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PCManager.Models
{
    public class PC
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        public double Weight { get; set; }

        [Required]
        public int Warranty { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public int Stock { get; set; }

        public virtual ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
    }

    public class PCComponent
    {
        [Required]
        public int PCId { get; set; }

        [ForeignKey(nameof(PCId))]
        public virtual PC PC { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string ComponentCode { get; set; } = null!;

        [ForeignKey(nameof(ComponentCode))]
        public virtual Component Component { get; set; } = null!;

        [Required]
        public int Amount { get; set; }
    }

    public class Component
    {
        [Key]
        [StringLength(10)]
        public string Code { get; set; } = null!;

        [Required]
        [MaxLength(300)]
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public int ComponentManufacturersId { get; set; }

        [ForeignKey(nameof(ComponentManufacturersId))]
        public virtual ComponentManufacturer Manufacturer { get; set; } = null!;

        [Required]
        public int ComponentTypesId { get; set; }

        [ForeignKey(nameof(ComponentTypesId))]
        public virtual ComponentType Type { get; set; } = null!;

        public virtual ICollection<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
    }

    public class ComponentManufacturer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Abbreviation { get; set; } = null!;

        [Required]
        [MaxLength(300)]
        public string FullName { get; set; } = null!;

        [Required]
        public DateTime FoundationDate { get; set; }

        public virtual ICollection<Component> Components { get; set; } = new List<Component>();
    }

    public class ComponentType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Abbreviation { get; set; } = null!;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        public virtual ICollection<Component> Components { get; set; } = new List<Component>();
    }
}