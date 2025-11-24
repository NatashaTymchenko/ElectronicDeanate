using System;
using System.Collections.Generic;

namespace ElectronicDeanate.DAL.Models
{
    public class Room
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Number { get; set; } = string.Empty;
        public int MaxCapacity { get; set; }
        public List<Guid> OccupantStudentIds { get; set; } = new List<Guid>();
        public override string ToString() => $"Room {Number} (cap {MaxCapacity}) Id:{Id}";
    }
}
