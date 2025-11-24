using System;
using System.IO;
using System.Linq;
using ElectronicDeanate.DAL;
using ElectronicDeanate.DAL.Models;
using ElectronicDeanate.DAL.Interfaces;
using ElectronicDeanate.BLL.Services;
using Xunit;
using ElectronicDeanate.BLL.Exceptions;

public class StudentServiceTests : IDisposable
{
    private readonly string _testDir;
    private readonly IRepository<Student> _sRepo;
    private readonly IRepository<Group> _gRepo;
    private readonly IRepository<Dormitory> _dRepo;
    private readonly StudentService _service;

    public StudentServiceTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "ed_test_" + Guid.NewGuid());
        Directory.CreateDirectory(_testDir);
        _sRepo = new FileRepository<Student>(Path.Combine(_testDir, "students.json"), s => s.Id);
        _gRepo = new FileRepository<Group>(Path.Combine(_testDir, "groups.json"), g => g.Id);
        _dRepo = new FileRepository<Dormitory>(Path.Combine(_testDir, "dorms.json"), d => d.Id);
        _service = new StudentService(_sRepo, _gRepo, _dRepo);
    }

    [Fact]
    public void AddStudent_Valid_Works()
    {
        var st = new Student { FirstName = "A", LastName = "B", StudentNumber = "N1" };
        _service.Add(st);
        var all = _service.GetAll().ToList();
        Assert.Single(all);
        Assert.Equal("N1", all[0].StudentNumber);
    }

    [Fact]
    public void AddStudent_DuplicateNumber_Throws()
    {
        var st1 = new Student { FirstName = "A", LastName = "B", StudentNumber = "N1" };
        var st2 = new Student { FirstName = "C", LastName = "D", StudentNumber = "N1" };
        _service.Add(st1);
        Assert.Throws<BusinessValidationException>(() => _service.Add(st2));
    }

    [Fact]
    public void DeleteStudent_RemovesRelations()
    {
        var g = new Group { Name = "G1" }; _gRepo.Add(g);
        var d = new Dormitory { Name = "D1" }; var room = new Room { Number = "R1", MaxCapacity = 2 }; d.Rooms.Add(room); _dRepo.Add(d);

        var st = new Student { FirstName = "X", LastName = "Y", StudentNumber = "S1" };
        _sRepo.Add(st);
        _service.AssignToGroup(st.Id, g.Id);
        _service.AssignToRoom(st.Id, room.Id);

        _service.Delete(st.Id);

        Assert.Empty(_service.GetAll());
        var gUpdated = _gRepo.GetById(g.Id);
        Assert.DoesNotContain(st.Id, gUpdated.StudentIds);
        var dUpdated = _dRepo.GetById(d.Id);
        Assert.DoesNotContain(st.Id, dUpdated.Rooms.First().OccupantStudentIds);
    }

    public void Dispose()
    {
        try { Directory.Delete(_testDir, true); } catch { }
    }
}
