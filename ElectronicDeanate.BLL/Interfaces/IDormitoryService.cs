using System;
using System.Collections.Generic;
using ElectronicDeanate.DAL.Models;

namespace ElectronicDeanate.BLL.Interfaces
{
    public interface IDormitoryService
    {
        IEnumerable<Dormitory> GetAll();
        Dormitory GetById(Guid id);
        void Add(Dormitory d);
        void Update(Dormitory d);
        void Delete(Guid id);
        void AssignStudentToRoom(Guid studentId, Guid dormitoryId, Guid roomId);
        void RemoveStudentFromRoom(Guid studentId, Guid dormitoryId, Guid roomId);
        IEnumerable<Student> GetOccupants(Guid dormitoryId);
    }
}
