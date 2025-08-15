using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Lab_35
{
    public class Student
    {
        public string Name { get; set; }
        public string Zone { get; set; }

        public Student(string name, string zone)
        {
            Name = name;
            Zone = zone;
        }
    }

    public class Bus
    {
        public string Zone { get; set; }
        public int Capacity { get; set; }
        public List<Student> Manifest { get; set; }

        public Bus(string zone, int capacity)
        {
            Zone = zone;
            Capacity = capacity;
            Manifest = new List<Student>();
        }

        public bool AddStudent(Student student)
        {
            if (Manifest.Count < Capacity)
            {
                Manifest.Add(student);
                return true;
            }
            return false;
        }
    }

    public class Program
    {
        public static void Main()
        {
            List<Student> students = new List<Student>
        {
            new Student("Alice", "A"),
            new Student("Bob", "A"),
            new Student("Charlie", "B"),
            new Student("David", "B"),
            new Student("Eve", "C")
        };

            List<Bus> buses = new List<Bus>
        {
            new Bus("A", 2),
            new Bus("B", 2),
            new Bus("C", 1)
        };

            foreach (var bus in buses)
            {
                var zoneStudents = students.Where(s => s.Zone == bus.Zone).ToList();
                foreach (var student in zoneStudents)
                {
                    if (!bus.AddStudent(student))
                    {
                        Console.WriteLine($"Bus {bus.Zone} is full. {student.Name} unassigned.");
                    }
                }
            }

            foreach (var bus in buses)
            {
                Console.WriteLine($"Bus {bus.Zone} Manifest: {string.Join(", ", bus.Manifest.Select(s => s.Name))}");
            }
        }
    }
}