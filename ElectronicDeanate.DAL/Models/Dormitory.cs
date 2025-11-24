using System;
using System.Collections.Generic;

namespace ElectronicDeanate.DAL.Models
{
    public class Dormitory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public List<Room> Rooms { get; set; } = new List<Room>();
        public override string ToString() => $"{Name} (rooms {Rooms.Count}) Id:{Id}";
    }
}
