using System;

namespace ElectronicDeanate.DAL.Models
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public Guid? GroupId { get; set; }
        public Guid? DormitoryRoomId { get; set; }

        public override string ToString() => $"{LastName} {FirstName} (№{StudentNumber}) Id:{Id}";
    }
}
