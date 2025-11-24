using System;
using System.Collections.Generic;
using System.Linq;
using ElectronicDeanate.BLL.Interfaces;
using ElectronicDeanate.BLL.Exceptions;
using ElectronicDeanate.DAL.Interfaces;
using ElectronicDeanate.DAL.Models;

namespace ElectronicDeanate.BLL.Services
{
    public class GroupService : IGroupService
    {
        private readonly IRepository<Group> _groupRepo;
        private readonly IRepository<Student> _studentRepo;

        public GroupService(IRepository<Group> groupRepo, IRepository<Student> studentRepo)
        {
            _groupRepo = groupRepo ?? throw new ArgumentNullException(nameof(groupRepo));
            _studentRepo = studentRepo ?? throw new ArgumentNullException(nameof(studentRepo));
        }

        public IEnumerable<Group> GetAll() => _groupRepo.GetAll();

        public Group GetById(Guid id)
        {
            var g = _groupRepo.GetById(id);
            if (g == null) throw new EntityNotFoundException("Group not found.");
            return g;
        }

        public void Add(Group group)
        {
            if (group == null) throw new BusinessValidationException("Group is null.");
            if (string.IsNullOrWhiteSpace(group.Name)) throw new BusinessValidationException("Group name required.");
            var exists = _groupRepo.GetAll().Any(x => x.Name.Equals(group.Name, StringComparison.OrdinalIgnoreCase));
            if (exists) throw new BusinessValidationException("Group with same name already exists.");
            _groupRepo.Add(group);
        }

        public void Update(Group group)
        {
            if (group == null) throw new BusinessValidationException("Group is null.");
            var existing = _groupRepo.GetById(group.Id);
            if (existing == null) throw new EntityNotFoundException("Group not found.");
            var other = _groupRepo.GetAll().FirstOrDefault(g => g.Name.Equals(group.Name, StringComparison.OrdinalIgnoreCase) && g.Id != group.Id);
            if (other != null) throw new BusinessValidationException("Another group with same name exists.");
            _groupRepo.Update(group);
        }

        public void Delete(Guid id)
        {
            var g = _groupRepo.GetById(id);
            if (g == null) throw new EntityNotFoundException("Group not found.");
            foreach (var sid in g.StudentIds.ToList())
            {
                var s = _studentRepo.GetById(sid);
                if (s != null)
                {
                    s.GroupId = null;
                    _studentRepo.Update(s);
                }
            }
            _groupRepo.Delete(id);
        }

        public void AddStudentToGroup(Guid studentId, Guid groupId)
        {
            var g = _groupRepo.GetById(groupId) ?? throw new EntityNotFoundException("Group not found.");
            var s = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            if (!g.StudentIds.Contains(studentId))
            {
                g.StudentIds.Add(studentId);
                _groupRepo.Update(g);
            }
            s.GroupId = groupId;
            _studentRepo.Update(s);
        }

        public void RemoveStudentFromGroup(Guid studentId, Guid groupId)
        {
            var g = _groupRepo.GetById(groupId) ?? throw new EntityNotFoundException("Group not found.");
            var s = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            if (g.StudentIds.Contains(studentId))
            {
                g.StudentIds.Remove(studentId);
                _groupRepo.Update(g);
            }
            if (s.GroupId.HasValue && s.GroupId.Value == groupId)
            {
                s.GroupId = null;
                _studentRepo.Update(s);
            }
        }
    }
}
