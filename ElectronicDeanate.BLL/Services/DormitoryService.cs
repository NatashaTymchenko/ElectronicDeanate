using System;
using System.Collections.Generic;
using System.Linq;
using ElectronicDeanate.BLL.Interfaces;
using ElectronicDeanate.BLL.Exceptions;
using ElectronicDeanate.DAL.Interfaces;
using ElectronicDeanate.DAL.Models;

namespace ElectronicDeanate.BLL.Services
{
    public class DormitoryService : IDormitoryService
    {
        private readonly IRepository<Dormitory> _dormRepo;
        private readonly IRepository<Student> _studentRepo;

        public DormitoryService(IRepository<Dormitory> dormRepo, IRepository<Student> studentRepo)
        {
            _dormRepo = dormRepo ?? throw new ArgumentNullException(nameof(dormRepo));
            _studentRepo = studentRepo ?? throw new ArgumentNullException(nameof(studentRepo));
        }

        public IEnumerable<Dormitory> GetAll() => _dormRepo.GetAll();

        public Dormitory GetById(Guid id)
        {
            var d = _dormRepo.GetById(id);
            if (d == null) throw new EntityNotFoundException("Dormitory not found.");
            return d;
        }

        public void Add(Dormitory d)
        {
            if (d == null) throw new BusinessValidationException("Dormitory is null.");
            if (string.IsNullOrWhiteSpace(d.Name)) throw new BusinessValidationException("Dormitory name required.");
            _dormRepo.Add(d);
        }

        public void Update(Dormitory d)
        {
            if (d == null) throw new BusinessValidationException("Dormitory is null.");
            var existing = _dormRepo.GetById(d.Id);
            if (existing == null) throw new EntityNotFoundException("Dormitory not found.");
            _dormRepo.Update(d);
        }

        public void Delete(Guid id)
        {
            var d = _dormRepo.GetById(id);
            if (d == null) throw new EntityNotFoundException("Dormitory not found.");
            foreach (var room in d.Rooms)
            {
                foreach (var sid in room.OccupantStudentIds.ToList())
                {
                    var s = _studentRepo.GetById(sid);
                    if (s != null && s.DormitoryRoomId == room.Id)
                    {
                        s.DormitoryRoomId = null;
                        _studentRepo.Update(s);
                    }
                }
            }
            _dormRepo.Delete(id);
        }

        public void AssignStudentToRoom(Guid studentId, Guid dormitoryId, Guid roomId)
        {
            var d = _dormRepo.GetById(dormitoryId) ?? throw new EntityNotFoundException("Dormitory not found.");
            var student = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            var room = d.Rooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null) throw new EntityNotFoundException("Room not found.");

            if (!room.OccupantStudentIds.Contains(studentId))
            {
                if (room.OccupantStudentIds.Count >= room.MaxCapacity)
                    throw new CapacityExceededException($"Room {room.Number} is full.");

                
                if (student.DormitoryRoomId.HasValue)
                {
                    RemoveStudentFromAnyRoom(studentId);
                }

                room.OccupantStudentIds.Add(studentId);
                _dormRepo.Update(d);
                student.DormitoryRoomId = room.Id;
                _studentRepo.Update(student);
            }
        }

        public void RemoveStudentFromRoom(Guid studentId, Guid dormitoryId, Guid roomId)
        {
            var d = _dormRepo.GetById(dormitoryId) ?? throw new EntityNotFoundException("Dormitory not found.");
            var student = _studentRepo.GetById(studentId) ?? throw new EntityNotFoundException("Student not found.");
            var room = d.Rooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null) throw new EntityNotFoundException("Room not found.");

            if (room.OccupantStudentIds.Contains(studentId))
            {
                room.OccupantStudentIds.Remove(studentId);
                _dormRepo.Update(d);
            }
            if (student.DormitoryRoomId.HasValue && student.DormitoryRoomId.Value == roomId)
            {
                student.DormitoryRoomId = null;
                _studentRepo.Update(student);
            }
        }

        public IEnumerable<Student> GetOccupants(Guid dormitoryId)
        {
            var d = _dormRepo.GetById(dormitoryId) ?? throw new EntityNotFoundException("Dormitory not found.");
            var res = new List<Student>();
            foreach (var room in d.Rooms)
            {
                foreach (var sid in room.OccupantStudentIds)
                {
                    var s = _studentRepo.GetById(sid);
                    if (s != null) res.Add(s);
                }
            }
            return res;
        }

        private void RemoveStudentFromAnyRoom(Guid studentId)
        {
            foreach (var dorm in _dormRepo.GetAll())
            {
                var room = dorm.Rooms.FirstOrDefault(r => r.OccupantStudentIds.Contains(studentId));
                if (room != null)
                {
                    room.OccupantStudentIds.Remove(studentId);
                    _dormRepo.Update(dorm);
                    var s = _studentRepo.GetById(studentId);
                    if (s != null && s.DormitoryRoomId == room.Id)
                    {
                        s.DormitoryRoomId = null;
                        _studentRepo.Update(s);
                    }
                    return;
                }
            }
        }
    }
}
