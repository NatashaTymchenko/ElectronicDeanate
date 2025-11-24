using System;
using System.IO;
using System.Linq;
using ElectronicDeanate.DAL.Models;
using ElectronicDeanate.DAL.Interfaces;
using ElectronicDeanate.BLL.Services;
using Xunit;
using ElectronicDeanate.DAL;

public class GroupDormPartialTests : IDisposable
{
    private readonly string _testDir;
    private readonly FileRepository<Student> _sRepo;
    private readonly FileRepository<Group> _gRepo;
    private readonly FileRepository<Dormitory> _dRepo;
    private readonly GroupService _groupService;
    private readonly DormitoryService _dormService;

    public GroupDormPartialTests()
    {
        _testDir = Path.Combine(Path.GetTempPath(), "ed_test_" + Guid.NewGuid());
        Directory.CreateDirectory(_testDir);
        _sRepo = new FileRepository<Student>(Path.Combine(_testDir, "students.json"), s => s.Id);
        _gRepo = new FileRepository<Group>(Path.Combine(_testDir, "groups.json"), g => g.Id);
        _dRepo = new FileRepository<Dormitory>(Path.Combine(_testDir, "dorms.json"), d => d.Id);
        _groupService = new GroupService(_gRepo, _sRepo);
        _dormService = new DormitoryService(_dRepo, _sRepo);
    }

    [Fact]
    public void AddGroup_AddStudentToGroup_Works()
    {
        var st = new Student { FirstName = "A", LastName = "B", StudentNumber = "N2" }; _sRepo.Add(st);
        var g = new Group { Name = "G1" }; _gRepo.Add(g);
        _groupService.AddStudentToGroup(st.Id, g.Id);
        var g2 = _gRepo.GetById(g.Id);
        Assert.Contains(st.Id, g2.StudentIds);
        var s2 = _sRepo.GetById(st.Id);
        Assert.Equal(g.Id, s2.GroupId);
    }

    [Fact]
    public void Dorm_AddAssignRemove_Works()
    {
        var st = new Student { FirstName = "A", LastName = "B", StudentNumber = "N3" }; _sRepo.Add(st);
        var d = new Dormitory { Name = "D1" }; var r = new Room { Number = "101", MaxCapacity = 1 }; d.Rooms.Add(r); _dRepo.Add(d);
        _dormService.AssignStudentToRoom(st.Id, d.Id, r.Id);
        var dorm = _dRepo.GetById(d.Id);
        Assert.Contains(st.Id, dorm.Rooms.First().OccupantStudentIds);
        _dormService.RemoveStudentFromRoom(st.Id, d.Id, r.Id);
        dorm = _dRepo.GetById(d.Id);
        Assert.DoesNotContain(st.Id, dorm.Rooms.First().OccupantStudentIds);
    }

    public void Dispose()
    {
        try { Directory.Delete(_testDir, true); } catch { }
    }
}
