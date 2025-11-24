using System;
using System.Collections.Generic;
using System.Linq;
using ElectronicDeanate.BLL.Interfaces;
using ElectronicDeanate.BLL.Exceptions;
using ElectronicDeanate.DAL.Interfaces;
using ElectronicDeanate.DAL.Models;

namespace ElectronicDeanate.BLL.Services
{
    public class StudentService : IStudentService
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Group> _groupRepo;
        private readonly IRepository<Dormitory> _dormRepo;

        public StudentService(IRepository<Student> studentRepo,
                              IRepository<Group> groupRepo,
                              IRepository<Dormitory> dormRepo)
        {
            _studentRepo = studentRepo ?? throw new ArgumentNullException(nameof(studentRepo));
            _groupRepo = groupRepo ?? throw new ArgumentNullException(nameof(groupRepo));
            _dormRepo = dormRepo ?? throw new ArgumentNullException(nameof(dormRepo));
        }

        public IEnumerable<Student> GetAll() => _studentRepo.GetAll();

        public Student GetById(Guid id)
        {
            var s = _studentRepo.GetById(id);
            if (s == null) throw new EntityNotFoundException("Student not found.");
            return s;
        }

        public void Add(Student student)
        {
            if (student == null) throw new BusinessValidationException("Student is null.");
            if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName))
                throw new BusinessValidationException("First and Last name required.");
            if (string.IsNullOrWhiteSpace(student.StudentNumber))
                throw new BusinessValidationException("Student number required.");

            var exists = _studentRepo.GetAll().Any(x => x.StudentNumber == student.StudentNumber);
            if (exists) throw new BusinessValidationException("Student number must be unique.");

            _studentRepo.Add(student);
        }

        public void Update(Student student)
        {
            var existing = _studentRepo.GetById(student.Id);
            if (existing == null) throw new EntityNotFoundException("Student not found.");
            var other = _studentRepo.GetAll().FirstOrDefault(s => s.StudentNumber == student.StudentNumber && s.Id != student.Id);
            if (other != null) throw new BusinessValidationException("Student number must be unique.");
            _studentRepo.Update(student);
        }

        public void Delete(Guid id)
        {
            var s = _studentRepo.GetById(id);
            if (s == null) throw new EntityNotFoundException("Student not found.");

            if (s.GroupId.HasValue)
            {
                var g = _groupRepo.GetById(s.GroupId.Value);
                if (g != null && g.StudentIds.Contains(s.Id))
                {
                    g.StudentIds.Remove(s.Id);
                    _groupRepo.Update(g);
                }
            }

            if (s.DormitoryRoomId.HasValue)
            {
                foreach (var dorm in _dormRepo.GetAll())
                {
                    var room = dorm.Rooms.FirstOrDefault(r => r.Id == s.DormitoryRoomId.Value);
                    if (room != null && room.OccupantStudentIds.Contains(s.Id))
                    {
                        room.OccupantStudentIds.Remove(s.Id);
                        _dormRepo.Update(dorm);
                        break;
                    }
                }
            }

            _studentRepo.Delete(id);
        }

        public IEnumerable<Student> SearchByName(string name)
        {
            var q = (name ?? string.Empty).Trim().ToLower();
            return _studentRepo.GetAll().Where(s =>
                s.FirstName.ToLower().Contains(q) || s.LastName.ToLower().Contains(q));
        }

        public IEnumerable<Student> GetByGroup(Guid groupId)
        {
            var g = _groupRepo.GetById(groupId) ?? throw new EntityNotFoundException("Group not found.");
            return g.StudentIds.Select(id => _studentRepo.GetById(id)).Where(s => s != null)!.Cast<Student>();
        }

        public void AssignToGroup(Guid studentId, Guid groupId)
        {
            var s = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            var g = _groupRepo.GetById(groupId) ?? throw new EntityNotFoundException("Group not found.");

            if (!g.StudentIds.Contains(studentId))
            {
                g.StudentIds.Add(studentId);
                _groupRepo.Update(g);
            }

            s.GroupId = groupId;
            _studentRepo.Update(s);
        }

        public void RemoveFromGroup(Guid studentId)
        {
            var s = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            if (!s.GroupId.HasValue) return;
            var g = _groupRepo.GetById(s.GroupId.Value);
            if (g != null && g.StudentIds.Contains(studentId))
            {
                g.StudentIds.Remove(studentId);
                _groupRepo.Update(g);
            }
            s.GroupId = null;
            _studentRepo.Update(s);
        }

        public void AssignToRoom(Guid studentId, Guid roomId)
        {
            var s = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");

            Dormitory? dormWithRoom = null;
            Room? targetRoom = null;
            foreach (var dorm in _dormRepo.GetAll())
            {
                var room = dorm.Rooms.FirstOrDefault(r => r.Id == roomId);
                if (room != null) { dormWithRoom = dorm; targetRoom = room; break; }
            }

            if (dormWithRoom == null || targetRoom == null) throw new EntityNotFoundException("Room not found.");

            if (targetRoom.OccupantStudentIds.Count >= targetRoom.MaxCapacity)
                throw new CapacityExceededException("Room is full.");

            
            if (s.DormitoryRoomId.HasValue)
            {
                foreach (var dorm in _dormRepo.GetAll())
                {
                    var rm = dorm.Rooms.FirstOrDefault(r => r.Id == s.DormitoryRoomId.Value);
                    if (rm != null && rm.OccupantStudentIds.Contains(s.Id))
                    {
                        rm.OccupantStudentIds.Remove(s.Id);
                        _dormRepo.Update(dorm);
                        break;
                    }
                }
            }

            if (!targetRoom.OccupantStudentIds.Contains(studentId))
            {
                targetRoom.OccupantStudentIds.Add(studentId);
                _dorm_repo_update(dormWithRoom); 
            }

            s.DormitoryRoomId = targetRoom.Id;
            _studentRepo.Update(s);
        }

    
        private void _dorm_repo_update(Dormitory dorm) => _dormRepo.Update(dorm);

        public void RemoveFromRoom(Guid studentId)
        {
            var s = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            if (!s.DormitoryRoomId.HasValue) return;
            foreach (var dorm in _dormRepo.GetAll())
            {
                var room = dorm.Rooms.FirstOrDefault(r => r.Id == s.DormitoryRoomId.Value);
                if (room != null && room.OccupantStudentIds.Contains(studentId))
                {
                    room.OccupantStudentIds.Remove(studentId);
                    _dormRepo.Update(dorm);
                    break;
                }
            }
            s.DormitoryRoomId = null;
            _studentRepo.Update(s);
        }
    }
}
