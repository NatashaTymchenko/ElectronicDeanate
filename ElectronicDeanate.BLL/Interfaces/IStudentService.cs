using System;
using System.Collections.Generic;
using ElectronicDeanate.DAL.Models;

namespace ElectronicDeanate.BLL.Interfaces
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAll();
        Student GetById(Guid id);
        void Add(Student student);
        void Update(Student student);
        void Delete(Guid id);
        IEnumerable<Student> SearchByName(string name);
        IEnumerable<Student> GetByGroup(Guid groupId);
        void AssignToGroup(Guid studentId, Guid groupId);
        void RemoveFromGroup(Guid studentId);
        void AssignToRoom(Guid studentId, Guid roomId);
        void RemoveFromRoom(Guid studentId);
    }
}
