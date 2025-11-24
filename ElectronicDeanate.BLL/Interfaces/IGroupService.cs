using System;
using System.Collections.Generic;
using ElectronicDeanate.DAL.Models;

namespace ElectronicDeanate.BLL.Interfaces
{
    public interface IGroupService
    {
        IEnumerable<Group> GetAll();
        Group GetById(Guid id);
        void Add(Group group);
        void Update(Group group);
        void Delete(Guid id);
        void AddStudentToGroup(Guid studentId, Guid groupId);
        void RemoveStudentFromGroup(Guid studentId, Guid groupId);
    }
}
