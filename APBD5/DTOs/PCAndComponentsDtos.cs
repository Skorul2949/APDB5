using System;
using System.Collections.Generic;

namespace PCManager.DTOs
{
    public class PCResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public double Weight { get; set; }
        public int Warranty { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Stock { get; set; }
    }

    public class PCDetailsResponseDto : PCResponseDto
    {
        public List<PCComponentDto> Components { get; set; } = new List<PCComponentDto>();
    }

    public class PCComponentDto
    {
        public int Amount { get; set; }
        public ComponentDto Component { get; set; } = null!;
    }

    public class ComponentDto
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ManufacturerDto Manufacturer { get; set; } = null!;
        public TypeDto Type { get; set; } = null!;
    }

    public class ManufacturerDto
    {
        public int Id { get; set; }
        public string Abbreviation { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string FoundationDate { get; set; } = null!;
    }

    public class TypeDto
    {
        public int Id { get; set; }
        public string Abbreviation { get; set; } = null!;
        public string Name { get; set; } = null!;
    }

    public class PCCreateUpdateDto
    {
        public string Name { get; set; } = null!;
        public double Weight { get; set; }
        public int Warranty { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Stock { get; set; }
    }
}