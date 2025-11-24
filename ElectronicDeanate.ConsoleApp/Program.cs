using System;
using System.IO;
using ElectronicDeanate.DAL;
using ElectronicDeanate.DAL.Models;
using ElectronicDeanate.DAL.Interfaces;
using ElectronicDeanate.BLL.Services;
using ElectronicDeanate.BLL.Interfaces;
using ElectronicDeanate.BLL.Exceptions;
using System.Linq;

namespace ElectronicDeanate.ConsoleApp
{
    class Program
    {
        static string DataDir => Path.Combine(AppContext.BaseDirectory, "data");
        static void Main()
        {
            
            var studentRepo = new FileRepository<Student>(Path.Combine(DataDir, "students.json"), s => s.Id);
            var groupRepo = new FileRepository<Group>(Path.Combine(DataDir, "groups.json"), g => g.Id);
            var dormRepo = new FileRepository<Dormitory>(Path.Combine(DataDir, "dorms.json"), d => d.Id);

            
            IStudentService studentService = new StudentService(studentRepo, groupRepo, dormRepo);
            IGroupService groupService = new GroupService(groupRepo, studentRepo);
            IDormitoryService dormService = new DormitoryService(dormRepo, studentRepo);

            SeedIfEmpty(studentRepo, groupRepo, dormRepo);

            while (true)
            {
                Console.WriteLine("\n=== Electronic Dean's Office ===");
                Console.WriteLine("1. Students");
                Console.WriteLine("2. Groups");
                Console.WriteLine("3. Dormitory");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();

                try
                {
                    if (c == "0") break;
                    if (c == "1") StudentsMenu(studentService, groupService);
                    else if (c == "2") GroupsMenu(groupService);
                    else if (c == "3") DormMenu(dormService, studentService);
                    else Console.WriteLine("Invalid choice.");
                }
                catch (BusinessValidationException ex) { Console.WriteLine($"Validation: {ex.Message}"); }
                catch (EntityNotFoundException ex) { Console.WriteLine($"Not found: {ex.Message}"); }
                catch (CapacityExceededException ex) { Console.WriteLine($"Capacity: {ex.Message}"); }
                catch (DataAccessException ex) { Console.WriteLine($"Data access error: {ex.Message}"); }
                catch (Exception ex) { Console.WriteLine($"Unexpected: {ex.Message}"); }
            }
        }

        static void SeedIfEmpty(IRepository<Student> sr, IRepository<Group> gr, IRepository<Dormitory> dr)
        {
            if (!sr.GetAll().Any())
            {
                var g = new Group { Name = "IPZ-21" };
                gr.Add(g);
                var s1 = new Student { FirstName = "Ivan", LastName = "Petrov", StudentNumber = "S1001", GroupId = g.Id };
                var s2 = new Student { FirstName = "Olena", LastName = "Koval", StudentNumber = "S1002" };
                sr.Add(s1); sr.Add(s2);
                g.StudentIds.Add(s1.Id);
                gr.Update(g);

                var dorm = new Dormitory { Name = "Dormitory #1" };
                dorm.Rooms.Add(new Room { Number = "101", MaxCapacity = 2 });
                dr.Add(dorm);
            }
        }

        static void StudentsMenu(IStudentService ss, IGroupService gs)
        {
            while (true)
            {
                Console.WriteLine("\n-- Students --");
                Console.WriteLine("1 Add\n2 Delete\n3 Update\n4 List\n5 View\n6 Search\n7 Assign to group\n8 Remove from group\n9 Assign to room\n10 Remove from room\n0 Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();
                if (c == "0") break;
                try
                {
                    if (c == "1")
                    {
                        var s = new Student();
                        Console.Write("First Name: "); s.FirstName = ReadNonEmpty();
                        Console.Write("Last Name: "); s.LastName = ReadNonEmpty();
                        Console.Write("Student Number: "); s.StudentNumber = ReadNonEmpty();
                        ss.Add(s);
                        Console.WriteLine("Student added.");
                    }
                    else if (c == "2")
                    {
                        var id = ReadGuid("Student Id: ");
                        ss.Delete(id);
                        Console.WriteLine("Deleted.");
                    }
                    else if (c == "3")
                    {
                        var id = ReadGuid("Student Id: ");
                        var st = ss.GetById(id);
                        Console.Write($"First Name ({st.FirstName}): "); var fn = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(fn)) st.FirstName = fn.Trim();
                        Console.Write($"Last Name ({st.LastName}): "); var ln = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(ln)) st.LastName = ln.Trim();
                        Console.Write($"Number ({st.StudentNumber}): "); var num = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(num)) st.StudentNumber = num.Trim();
                        ss.Update(st);
                        Console.WriteLine("Updated.");
                    }
                    else if (c == "4")
                    {
                        foreach (var s in ss.GetAll()) Console.WriteLine(s);
                    }
                    else if (c == "5")
                    {
                        var id = ReadGuid("Student Id: ");
                        var s = ss.GetById(id);
                        Console.WriteLine(s);
                    }
                    else if (c == "6")
                    {
                        Console.Write("Search (first or last name): ");
                        var q = Console.ReadLine() ?? "";
                        foreach (var r in ss.SearchByName(q)) Console.WriteLine(r);
                    }
                    else if (c == "7")
                    {
                        var sid = ReadGuid("Student Id: ");
                        var gid = ReadGuid("Group Id: ");
                        ss.AssignToGroup(sid, gid);
                        Console.WriteLine("Assigned to group.");
                    }
                    else if (c == "8")
                    {
                        var sid = ReadGuid("Student Id: ");
                        ss.RemoveFromGroup(sid);
                        Console.WriteLine("Removed from group.");
                    }
                    else if (c == "9")
                    {
                        var sid = ReadGuid("Student Id: ");
                        var rid = ReadGuid("Room Id: ");
                        ss.AssignToRoom(sid, rid);
                        Console.WriteLine("Assigned to room.");
                    }
                    else if (c == "10")
                    {
                        var sid = ReadGuid("Student Id: ");
                        ss.RemoveFromRoom(sid);
                        Console.WriteLine("Removed from room.");
                    }
                    else Console.WriteLine("Invalid command.");
                }
                catch (Exception) { throw; }
            }
        }

        static void GroupsMenu(IGroupService gs)
        {
            while (true)
            {
                Console.WriteLine("\n-- Groups --");
                Console.WriteLine("1 Add\n2 Delete\n3 Update\n4 List\n5 View\n6 Add student\n7 Remove student\n0 Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();
                if (c == "0") break;
                try
                {
                    if (c == "1")
                    {
                        var g = new Group();
                        Console.Write("Group name: "); g.Name = ReadNonEmpty();
                        gs.Add(g);
                        Console.WriteLine("Group added.");
                    }
                    else if (c == "2")
                    {
                        var id = ReadGuid("Group Id: ");
                        gs.Delete(id);
                        Console.WriteLine("Group deleted.");
                    }
                    else if (c == "3")
                    {
                        var id = ReadGuid("Group Id: ");
                        var g = gs.GetById(id);
                        Console.Write($"Name ({g.Name}): "); var n = Console.ReadLine(); if (!string.IsNullOrWhiteSpace(n)) g.Name = n.Trim();
                        gs.Update(g);
                        Console.WriteLine("Updated.");
                    }
                    else if (c == "4")
                    {
                        foreach (var g in gs.GetAll()) Console.WriteLine(g);
                    }
                    else if (c == "5")
                    {
                        var id = ReadGuid("Group Id: ");
                        var g = gs.GetById(id);
                        Console.WriteLine(g);
                        Console.WriteLine("Students in group:");
                        foreach (var sid in g.StudentIds) Console.WriteLine(sid);
                    }
                    else if (c == "6")
                    {
                        var sid = ReadGuid("Student Id: ");
                        var gid = ReadGuid("Group Id: ");
                        gs.AddStudentToGroup(sid, gid);
                        Console.WriteLine("Student added to group.");
                    }
                    else if (c == "7")
                    {
                        var sid = ReadGuid("Student Id: ");
                        var gid = ReadGuid("Group Id: ");
                        gs.RemoveStudentFromGroup(sid, gid);
                        Console.WriteLine("Student removed from group.");
                    }
                    else Console.WriteLine("Invalid command.");
                }
                catch (Exception) { throw; }
            }
        }

        static void DormMenu(IDormitoryService ds, IStudentService ss)
        {
            while (true)
            {
                Console.WriteLine("\n-- Dormitory --");
                Console.WriteLine("1 Add dormitory\n2 List\n3 View\n4 Assign\n5 Remove\n0 Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();
                if (c == "0") break;
                try
                {
                    if (c == "1")
                    {
                        var d = new Dormitory();
                        Console.Write("Dormitory name: "); d.Name = ReadNonEmpty();
                        Console.Write("Number of rooms: ");
                        if (!int.TryParse(Console.ReadLine(), out int cnt) || cnt <= 0) { Console.WriteLine("Invalid number"); continue; }
                        for (int i = 0; i < cnt; i++)
                        {
                            Console.Write($"Room number #{i + 1}: "); var num = ReadNonEmpty();
                            Console.Write($"Max capacity: ");
                            if (!int.TryParse(Console.ReadLine(), out int cap) || cap <= 0) { Console.WriteLine("Invalid number"); i--; continue; }
                            d.Rooms.Add(new Room { Number = num, MaxCapacity = cap });
                        }
                        ds.Add(d);
                        Console.WriteLine("Dormitory added.");
                    }
                    else if (c == "2")
                    {
                        foreach (var d in ds.GetAll()) Console.WriteLine(d);
                    }
                    else if (c == "3")
                    {
                        var id = ReadGuid("Dormitory Id: ");
                        var d = ds.GetById(id);
                        Console.WriteLine(d);
                        foreach (var r in d.Rooms) Console.WriteLine($" - {r} Occupants: {r.OccupantStudentIds.Count}");
                    }
                    else if (c == "4")
                    {
                        var sid = ReadGuid("Student Id: ");
                        var did = ReadGuid("Dormitory Id: ");
                        var dorm = ds.GetById(did);
                        Console.WriteLine("Available rooms:");
                        foreach (var r in dorm.Rooms) Console.WriteLine($"{r.Id} -> {r.Number} ({r.OccupantStudentIds.Count}/{r.MaxCapacity})");
                        var rid = ReadGuid("Room Id: ");
                        ds.AssignStudentToRoom(sid, did, rid);
                        Console.WriteLine("Assigned.");
                    }
                    else if (c == "5")
                    {
                        var sid = ReadGuid("Student Id: ");
                        var did = ReadGuid("Dormitory Id: ");
                        var dorm = ds.GetById(did);
                        Console.WriteLine("Rooms:");
                        foreach (var r in dorm.Rooms) Console.WriteLine($"{r.Id} -> {r.Number} ({r.OccupantStudentIds.Count}/{r.MaxCapacity})");
                        var rid = ReadGuid("Room Id: ");
                        ds.RemoveStudentFromRoom(sid, did, rid);
                        Console.WriteLine("Removed.");
                    }
                    else Console.WriteLine("Invalid command.");
                }
                catch (Exception) { throw; }
            }
        }

        static string ReadNonEmpty()
        {
            var s = Console.ReadLine() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(s))
            {
                Console.Write("Enter a value (not empty): ");
                s = Console.ReadLine() ?? string.Empty;
            }
            return s.Trim();
        }

        static Guid ReadGuid(string prompt)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (!Guid.TryParse(s, out var id))
            {
                Console.WriteLine("Invalid Id format. Try again.");
                return ReadGuid(prompt);
            }
            return id;
        }
    }
}
