using System;

namespace ConsoleApp12
{
 
    class Person
    {
        protected string name;
        protected int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"[Single - Person] Name: {name}, Age: {age}");
        }
    }

    class Student : Person
    {
        private string major;

        public Student(string name, int age, string major) : base(name, age)
        {
            this.major = major;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Single - Student] Name: {name}, Age: {age}, Major: {major}");
        }
    }

   
    class Device
    {
        protected string brand;

        public Device(string brand)
        {
            this.brand = brand;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"[Multilevel - Device] Brand: {brand}");
        }
    }

    class Computer : Device
    {
        protected int ramGb;

        public Computer(string brand, int ramGb) : base(brand)
        {
            this.ramGb = ramGb;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Multilevel - Computer] Brand: {brand}, RAM: {ramGb} GB");
        }
    }

    class Laptop : Computer
    {
        private double weightKg;

        public Laptop(string brand, int ramGb, double weightKg) : base(brand, ramGb)
        {
            this.weightKg = weightKg;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Multilevel - Laptop] Brand: {brand}, RAM: {ramGb} GB, Weight: {weightKg} kg");
        }
    }

    
    class Employee
    {
        protected string fullName;

        public Employee(string fullName)
        {
            this.fullName = fullName;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"[Hierarchical - Employee] Name: {fullName}");
        }
    }

    class FullTimeEmployee : Employee
    {
        private double monthlySalary;

        public FullTimeEmployee(string fullName, double monthlySalary) : base(fullName)
        {
            this.monthlySalary = monthlySalary;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Hierarchical - FullTime] Name: {fullName}, Salary: {monthlySalary}");
        }
    }

    class PartTimeEmployee : Employee
    {
        private int hoursWorked;

        public PartTimeEmployee(string fullName, int hoursWorked) : base(fullName)
        {
            this.hoursWorked = hoursWorked;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"[Hierarchical - PartTime] Name: {fullName}, Hours: {hoursWorked}");
        }
    }

    
    interface IPrintable
    {
        void Print();
    }

    interface ISaveable
    {
        void Save();
    }

    class Report : IPrintable, ISaveable
    {
        private string title;
        private int pageCount;

        public Report(string title, int pageCount)
        {
            this.title = title;
            this.pageCount = pageCount;
        }

        public void Print()
        {
            Console.WriteLine($"Printing report '{title}' ({pageCount} pages)...");
        }

        public void Save()
        {
            Console.WriteLine($"Saving report '{title}' to disk...");
        }

        public void ShowInfo()
        {
            Console.WriteLine($"[Multiple via Interfaces - Report] Title: {title}, Pages: {pageCount}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Single Inheritance");
            Student student = new Student("Turan", 19, "Computer Science");
            student.ShowInfo();

            Console.WriteLine("\nMultilevel Inheritance");
            Laptop laptop = new Laptop("HP", 16, 1.65);
            laptop.ShowInfo();

            Console.WriteLine("\nHierarchical Inheritance");
            FullTimeEmployee ftEmp = new FullTimeEmployee("Aysel", 1800);
            PartTimeEmployee ptEmp = new PartTimeEmployee("Murad", 60);
            ftEmp.ShowInfo();
            ptEmp.ShowInfo();

            Console.WriteLine("\nMultiple Inheritance (Interfaces)");
            Report report = new Report("Semester Summary", 12);
            report.ShowInfo();
            report.Print();
            report.Save();
        }
    }
}