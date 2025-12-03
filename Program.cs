using System;
using System.Collections.Generic;
using System.Linq;

namespace Cw
{
    // --- CLASS DESIGN ---
    public class Person
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public Person(string name, string phone, string email, string role)
        {
            Name = name;
            Telephone = phone;
            Email = email;
            Role = role;
        }

        // Virtual method for Polymorphism
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Role: {Role} | Name: {Name} | Phone: {Telephone} | Email: {Email}");
        }
    }

    public class Teacher : Person
    {
        public double Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        public Teacher(string name, string phone, string email, double salary, string sub1, string sub2)
            : base(name, phone, email, "Teacher")
        {
            Salary = salary;
            Subject1 = sub1;
            Subject2 = sub2;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"   -> Salary: {Salary} | Subjects: {Subject1}, {Subject2}");
        }
    }

    public class Admin : Person
    {
        public double Salary { get; set; }
        public string EmploymentType { get; set; }
        public int WorkingHours { get; set; }

        public Admin(string name, string phone, string email, double salary, string type, int hours)
            : base(name, phone, email, "Admin")
        {
            Salary = salary;
            EmploymentType = type;
            WorkingHours = hours;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"   -> Salary: {Salary} | Type: {EmploymentType} | Hours: {WorkingHours}");
        }
    }

    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public Student(string name, string phone, string email, string s1, string s2, string s3)
            : base(name, phone, email, "Student")
        {
            Subject1 = s1;
            Subject2 = s2;
            Subject3 = s3;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"   -> Subjects: {Subject1}, {Subject2}, {Subject3}");
        }
    }

    // --- MAIN PROGRAM ---
    class Program
    {
        // Global list to store all people (Polymorphism in action)
        static List<Person> peopleList = new List<Person>();

        // Predefined list of available subjects
        static string[] availableSubjects = {
            "Mathematics", "Physics", "Chemistry", "C# Programming",
            "UML Design", "History", "English Literature", "Business Management"
        };

        static void Main(string[] args)
        {
            // Load sample data
            peopleList.Add(new Student("Nguyen Van A", "0901234567", "a@gmail.com", "Mathematics", "Physics", "Chemistry"));
            peopleList.Add(new Teacher("Mr. Tuan", "0987654321", "tuan@gre.ac.uk", 2000, "C# Programming", "UML Design"));

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== EDUCATION CENTRE MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. Add New Person");
                Console.WriteLine("2. View All People");
                Console.WriteLine("3. View By Role");
                Console.WriteLine("4. Edit Person");
                Console.WriteLine("5. Delete Person");
                Console.WriteLine("6. Exit");
                Console.Write("Enter choice (1-6): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddPerson(); break;
                    case "2": ViewAll(); break;
                    case "3": ViewByRole(); break;
                    case "4": EditPerson(); break;
                    case "5": DeletePerson(); break;
                    case "6": running = false; break;
                    default: Console.WriteLine("Invalid choice!"); break;
                }
            }
        }

        // --- 1. ADD PERSON ---
        static void AddPerson()
        {
            Console.WriteLine("\n--- Add New Person ---");
            Console.WriteLine("Select Role:");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Admin");
            Console.WriteLine("3. Student");
            Console.Write("Your choice: ");
            string roleOpt = Console.ReadLine();

            if (roleOpt != "1" && roleOpt != "2" && roleOpt != "3")
            {
                Console.WriteLine("Invalid Role! Return to menu.");
                return;
            }

            Console.Write("Name: ");
            string name = Console.ReadLine();

            // Pass 'null' because we are adding a new person (no ID to exclude from duplicate check)
            string phone = GetValidPhone(null);
            string email = GetValidEmail(null);

            if (roleOpt == "1") // Teacher
            {
                Console.Write("Salary: ");
                if (!double.TryParse(Console.ReadLine(), out double sal)) sal = 0;

                // Teachers require 2 subjects
                List<string> subs = GetUniqueSubjects(2);
                if (subs == null) return;

                peopleList.Add(new Teacher(name, phone, email, sal, subs[0], subs[1]));
            }
            else if (roleOpt == "2") // Admin
            {
                Console.Write("Salary: ");
                if (!double.TryParse(Console.ReadLine(), out double sal)) sal = 0;

                // Select employment type using a numeric menu
                string type = GetEmploymentTypeMenu();

                Console.Write("Working Hours: ");
                if (!int.TryParse(Console.ReadLine(), out int hours)) hours = 0;

                peopleList.Add(new Admin(name, phone, email, sal, type, hours));
            }
            else if (roleOpt == "3") // Student
            {
                // Students require 3 subjects
                List<string> subs = GetUniqueSubjects(3);
                if (subs == null) return;

                peopleList.Add(new Student(name, phone, email, subs[0], subs[1], subs[2]));
            }

            Console.WriteLine("Added successfully!");
        }

        // --- 2. VIEW ALL ---
        static void ViewAll()
        {
            Console.WriteLine("\n--- List All People ---");
            if (peopleList.Count == 0) Console.WriteLine("No data.");
            for (int i = 0; i < peopleList.Count; i++)
            {
                Console.Write($"[{i}] ");
                peopleList[i].DisplayInfo();
            }
        }

        // --- 3. VIEW BY ROLE ---
        static void ViewByRole()
        {
            Console.WriteLine("\n--- View By Role ---");
            Console.WriteLine("1. Teacher");
            Console.WriteLine("2. Admin");
            Console.WriteLine("3. Student");
            Console.Write("Select role to view (1-3): ");
            string choice = Console.ReadLine();

            string filterRole = "";
            if (choice == "1") filterRole = "Teacher";
            else if (choice == "2") filterRole = "Admin";
            else if (choice == "3") filterRole = "Student";
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Console.WriteLine($"\n--- List of {filterRole}s ---");
            bool found = false;
            foreach (var p in peopleList)
            {
                if (p.Role == filterRole)
                {
                    p.DisplayInfo();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("No records found.");
        }

        // --- 4. EDIT PERSON ---
        static void EditPerson()
        {
            ViewAll();
            Console.Write("Enter ID (index) to edit: ");

            if (int.TryParse(Console.ReadLine(), out int id) && id >= 0 && id < peopleList.Count)
            {
                var p = peopleList[id];
                bool editing = true;

                while (editing)
                {
                    Console.WriteLine($"\n--- Editing: {p.Name} ({p.Role}) ---");
                    Console.WriteLine("1. Edit Name");
                    Console.WriteLine("2. Edit Phone");
                    Console.WriteLine("3. Edit Email");

                    // Contextual menu based on Role
                    if (p is Teacher) { Console.WriteLine("4. Edit Salary"); Console.WriteLine("5. Edit Subjects"); }
                    if (p is Admin) { Console.WriteLine("4. Edit Salary"); Console.WriteLine("5. Edit Employment Type"); Console.WriteLine("6. Edit Working Hours"); }
                    if (p is Student) { Console.WriteLine("4. Edit Subjects"); }

                    Console.WriteLine("0. Finish Editing");
                    Console.Write("Select field to edit: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "0": editing = false; break;
                        case "1":
                            Console.Write("Enter new Name: ");
                            string n = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(n)) p.Name = n;
                            break;
                        case "2":
                            // Validate phone, pass 'p' to ignore self-duplicate check
                            string ph = GetValidPhone(p);
                            p.Telephone = ph;
                            break;
                        case "3":
                            // Validate email, pass 'p' to ignore self-duplicate check
                            string em = GetValidEmail(p);
                            p.Email = em;
                            break;
                        case "4":
                            if (p is Teacher t)
                            {
                                Console.Write("Enter new Salary: ");
                                if (double.TryParse(Console.ReadLine(), out double s)) t.Salary = s;
                            }
                            else if (p is Admin a)
                            {
                                Console.Write("Enter new Salary: ");
                                if (double.TryParse(Console.ReadLine(), out double s)) a.Salary = s;
                            }
                            else if (p is Student s) UpdateSubjects(s); 
                            break;
                        case "5":
                            if (p is Teacher t2) UpdateSubjects(t2); 
                            else if (p is Admin a2) a2.EmploymentType = GetEmploymentTypeMenu();
                            break;
                        case "6":
                            if (p is Admin a3)
                            {
                                Console.Write("Enter new Working Hours: ");
                                if (int.TryParse(Console.ReadLine(), out int h)) a3.WorkingHours = h;
                            }
                            break;
                        default:
                            Console.WriteLine("Invalid selection.");
                            break;
                    }
                    if (choice != "0") Console.WriteLine("Value updated!");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID!");
            }
        }

        // --- 5. DELETE PERSON ---
        static void DeletePerson()
        {
            ViewAll();
            Console.Write("Enter ID (index) to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id) && id >= 0 && id < peopleList.Count)
            {
                peopleList.RemoveAt(id);
                Console.WriteLine("Deleted successfully!");
            }
            else { Console.WriteLine("Invalid ID!"); }
        }

        // --- VALIDATION & HELPER METHODS ---

 
        static string GetValidPhone(Person currentPerson)
        {
            while (true)
            {
                Console.Write("Phone (10 digits): ");
                string input = Console.ReadLine();

                // 1. Check Format
                if (input.Length != 10 || !long.TryParse(input, out _))
                {
                    Console.WriteLine("Error: Must be exactly 10 digits.");
                    continue;
                }

                // 2. Check Uniqueness
                bool isDuplicate = false;
                foreach (var p in peopleList)
                {
                    // If editing, skip comparing with self
                    if (currentPerson != null && p == currentPerson) continue;

                    if (p.Telephone == input)
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (isDuplicate)
                {
                    Console.WriteLine($"Error: Phone number '{input}' already exists in the system. Please enter a different one.");
                }
                else
                {
                    return input; 
                }
            }
        }

        // Method to validate Email: Checks format AND Uniqueness
        static string GetValidEmail(Person currentPerson)
        {
            while (true)
            {
                Console.Write("Email: ");
                string input = Console.ReadLine();

                // 1. Check Format
                if (!CheckEmailFormat(input))
                {
                    Console.WriteLine("Error: Invalid email format (must contain '.', one '@', not at start/end).");
                    continue;
                }

                // 2. Check Uniqueness
                bool isDuplicate = false;
                foreach (var p in peopleList)
                {
                    // If editing, skip comparing with self
                    if (currentPerson != null && p == currentPerson) continue;

                    if (p.Email.ToLower() == input.ToLower()) // Case-insensitive check
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (isDuplicate)
                {
                    Console.WriteLine($"Error: Email '{input}' already exists. Please enter a different one.");
                }
                else
                {
                    return input;
                }
            }
        }

        static bool CheckEmailFormat(string input)
        {
            if (string.IsNullOrEmpty(input)) return false;
            bool hasDot = input.Contains(".");
            int atCount = input.Count(c => c == '@');
            bool notStartEnd = !input.StartsWith("@") && !input.EndsWith("@") && !input.StartsWith(".") && !input.EndsWith(".");
            return hasDot && atCount == 1 && notStartEnd;
        }

        // Helper method to display a menu for Employment Type
        static string GetEmploymentTypeMenu()
        {
            while (true)
            {
                Console.WriteLine("Select Employment Type:");
                Console.WriteLine("1. Full-time");
                Console.WriteLine("2. Part-time");
                Console.Write("Choice: ");
                string c = Console.ReadLine();
                if (c == "1") return "Full-time";
                if (c == "2") return "Part-time";
                Console.WriteLine("Invalid choice. Please select 1 or 2.");
            }
        }

        // Helper method to update subjects 
        static void UpdateSubjects(Person p)
        {
            Console.WriteLine("Do you want to clear old subjects and select new ones?");
            Console.WriteLine("1. Yes");
            Console.WriteLine("2. No");
            string c = Console.ReadLine();

            if (c == "1")
            {
                if (p is Teacher t)
                {
                    List<string> newSubs = GetUniqueSubjects(2);
                    if (newSubs != null)
                    {
                        t.Subject1 = newSubs[0];
                        t.Subject2 = newSubs[1];
                    }
                }
                else if (p is Student s)
                {
                    List<string> newSubs = GetUniqueSubjects(3);
                    if (newSubs != null)
                    {
                        s.Subject1 = newSubs[0];
                        s.Subject2 = newSubs[1];
                        s.Subject3 = newSubs[2];
                    }
                }
            }
        }

        // Method to handle subject selection menu and ensure uniqueness
        static List<string> GetUniqueSubjects(int quantityNeeded)
        {
            List<string> currentSelection = new List<string>();
            Console.WriteLine($"\n--- Please select {quantityNeeded} unique subjects ---");
            for (int i = 0; i < availableSubjects.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {availableSubjects[i]}");
            }
            Console.WriteLine("0. CANCEL");

            while (currentSelection.Count < quantityNeeded)
            {
                Console.Write($"Select Subject #{currentSelection.Count + 1}: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice))
                {
                    if (choice == 0) return null; // User cancelled
                    if (choice >= 1 && choice <= availableSubjects.Length)
                    {
                        string selected = availableSubjects[choice - 1];
                        if (currentSelection.Contains(selected))
                            Console.WriteLine("Error: Already selected.");
                        else
                        {
                            currentSelection.Add(selected);
                            Console.WriteLine($"-> Selected: {selected}");
                        }
                    }
                    else Console.WriteLine("Invalid number.");
                }
                else Console.WriteLine("Invalid input.");
            }
            return currentSelection;
        }
    }
}