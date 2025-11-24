using System;
using System.Collections.Generic;

namespace ElectronicDeanate.DAL.Models
{
    public class Group
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public List<Guid> StudentIds { get; set; } = new List<Guid>();
        public override string ToString() => $"{Name} (Id:{Id})";
    }
}
