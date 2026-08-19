using System;
using System.Collections.Generic;

namespace TaskPlanner
{
    // Represents a single task inside a category
    class Task
    {
        public string Name { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsImportant { get; set; }

        public Task(string name, DateTime dueDate, bool isImportant = false)
        {
            Name        = name;
            DueDate     = dueDate;
            IsImportant = isImportant;
        }

        // Returns task name and due date for table display
        public string ToDisplayString()
        {
            string dateStr = DueDate.ToString("dd/MM/yyyy");
            string display = $"{Name} ({dateStr})";
            if (display.Length > 30)
                display = display.Substring(0, 30);
            return display; 
        }
    }

    // Represents a category that owns a list of tasks
    class Category
    {
        public string Name { get; set; }
        public List<Task> Tasks { get; set; }

        public Category(string name)
        {
            Name  = name;
            Tasks = new List<Task>();
        }
    }

    class FinalCode
    {
        static List<Category> categories = new List<Category>();

        static void Main(string[] args)
        {
            // Start with three default categories
            categories.Add(new Category("Personal"));
            categories.Add(new Category("Work"));
            categories.Add(new Category("Family"));

            while (true)
            {
                Console.Clear();
                PrintTable();
                ShowMenu();
                HandleMenuChoice(Console.ReadLine());
            }
        }

        // Prints all available menu options
        static void ShowMenu()
        {
            Console.WriteLine("\n========== MENU ==========");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. Delete Task");
            Console.WriteLine("3. Add Category");
            Console.WriteLine("4. Delete Category");
            Console.WriteLine("5. Move Task Up/Down");
            Console.WriteLine("6. Move Task to Another Category");
            Console.WriteLine("7. Mark Task as Important");
            Console.WriteLine("8. Exit");
            Console.WriteLine("===========================");
            Console.Write(">> ");
        }

        // Routes user choice to the correct feature
        static void HandleMenuChoice(string choice)
        {
            switch (choice)
            {
                case "1": AddTask();            break;
                case "2": DeleteTask();         break;
                case "3": AddCategory();        break;
                case "4": DeleteCategory();     break;
                case "5": MoveTaskPriority();   break;
                case "6": MoveTaskToCategory(); break;
                case "7": MarkTaskImportant();  break;
                case "8": Environment.Exit(0);  break;
                default:  ShowError("Invalid option. Please try again."); break;
            }
        }

        // Prints all categories and tasks in a table
        static void PrintTable()
        {
            int max = 0;
            foreach (Category cat in categories)
                if (cat.Tasks.Count > max)
                    max = cat.Tasks.Count;

            int colWidth   = 32;
            int totalWidth = colWidth * categories.Count + 10;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(new string(' ', 12) + "TASK PLANNER");
            Console.WriteLine(new string(' ', 10) + new string('-', totalWidth));

            Console.Write("{0,10}|", "item #");
            foreach (Category cat in categories)
                Console.Write("{0," + colWidth + "}|", cat.Name);
            Console.WriteLine();

            Console.WriteLine(new string(' ', 10) + new string('-', totalWidth));

            for (int i = 0; i < max; i++)
            {
                Console.Write("{0,10}|", i);
                foreach (Category cat in categories)
                    PrintCell(cat, i, colWidth);
                Console.WriteLine();
            }

            Console.ResetColor();
        }

        // Prints one table cell -- task name or N/A
        static void PrintCell(Category cat, int index, int colWidth)
        {
            if (cat.Tasks.Count > index)
            {
                Task t = cat.Tasks[index];
                // Important tasks appear in red
                Console.ForegroundColor = t.IsImportant ? ConsoleColor.Red : ConsoleColor.Blue;
                Console.Write("{0," + colWidth + "}|", t.ToDisplayString());
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else
            {
                Console.Write("{0," + colWidth + "}|", "N/A");
            }
        }

        // Adds a new task to chosen category
        static void AddTask()
        {
            Category cat = AskCategory();
            if (cat == null) return;

            Console.Write("Task name (max 30 chars): ");
            string name = Console.ReadLine();
            if (name.Length > 30) name = name.Substring(0, 30);

            DateTime due = AskDate();
            cat.Tasks.Add(new Task(name, due));

            Console.WriteLine("Task added! Press Enter to continue...");
            Console.ReadLine();
        }

        // Deletes an existing task from chosen category
        static void DeleteTask()
        {
            Category cat = AskCategory();
            if (cat == null) return;

            if (cat.Tasks.Count == 0)
            {
                ShowError("This category has no tasks.");
                return;
            }

            int index = AskTaskIndex(cat);
            if (index < 0) return;

            cat.Tasks.RemoveAt(index);
            Console.WriteLine("Task deleted! Press Enter to continue...");
            Console.ReadLine();
        }

        // Adds a new category to the planner
        static void AddCategory()
        {
            Console.Write("Enter new category name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Category name cannot be empty.");
                return;
            }

            categories.Add(new Category(name));
            Console.WriteLine($"Category '{name}' added! Press Enter to continue...");
            Console.ReadLine();
        }

        // Deletes a category and all its tasks
        static void DeleteCategory()
        {
            Category cat = AskCategory();
            if (cat == null) return;

            Console.Write($"Delete '{cat.Name}' and all its tasks? (yes/no): ");
            if (Console.ReadLine().ToLower() == "yes")
            {
                categories.Remove(cat);
                Console.WriteLine("Category deleted! Press Enter to continue...");
            }
            else
            {
                Console.WriteLine("Cancelled. Press Enter to continue...");
            }
            Console.ReadLine();
        }

        // Moves a task up or down in its priority list
        static void MoveTaskPriority()
        {
            Category cat = AskCategory();
            if (cat == null) return;

            if (cat.Tasks.Count < 2)
            {
                ShowError("Need at least 2 tasks to move.");
                return;
            }

            int index = AskTaskIndex(cat);
            if (index < 0) return;

            Console.Write("Move (u)p or (d)own? ");
            string dir = Console.ReadLine().ToLower();

            if (dir == "u" && index > 0)
            {
                // Swap with the task above
                Task temp             = cat.Tasks[index];
                cat.Tasks[index]      = cat.Tasks[index - 1];
                cat.Tasks[index - 1]  = temp;
                Console.WriteLine("Task moved up! Press Enter to continue...");
            }
            else if (dir == "d" && index < cat.Tasks.Count - 1)
            {
                // Swap with the task below
                Task temp             = cat.Tasks[index];
                cat.Tasks[index]      = cat.Tasks[index + 1];
                cat.Tasks[index + 1]  = temp;
                Console.WriteLine("Task moved down! Press Enter to continue...");
            }
            else
            {
                ShowError("Cannot move task in that direction.");
                return;
            }
            Console.ReadLine();
        }

        // Moves a task from one category to another
        static void MoveTaskToCategory()
        {
            Console.WriteLine("Select SOURCE category:");
            Category source = AskCategory();
            if (source == null) return;

            if (source.Tasks.Count == 0)
            {
                ShowError("This category has no tasks.");
                return;
            }

            int index = AskTaskIndex(source);
            if (index < 0) return;

            Console.WriteLine("Select DESTINATION category:");
            Category destination = AskCategory();
            if (destination == null) return;

            if (destination == source)
            {
                ShowError("Source and destination cannot be the same.");
                return;
            }

            // Remove from source and add to destination
            Task task = source.Tasks[index];
            source.Tasks.RemoveAt(index);
            destination.Tasks.Add(task);

            Console.WriteLine($"Task moved to '{destination.Name}'! Press Enter to continue...");
            Console.ReadLine();
        }

        // Toggles the important flag on a task
        static void MarkTaskImportant()
        {
            Category cat = AskCategory();
            if (cat == null) return;

            if (cat.Tasks.Count == 0)
            {
                ShowError("This category has no tasks.");
                return;
            }

            int index = AskTaskIndex(cat);
            if (index < 0) return;

            cat.Tasks[index].IsImportant = !cat.Tasks[index].IsImportant;
            string status = cat.Tasks[index].IsImportant ? "marked as important" : "unmarked";
            Console.WriteLine($"Task {status}! Press Enter to continue...");
            Console.ReadLine();
        }

        // Asks user to pick a category by number
        static Category AskCategory()
        {
            Console.WriteLine("Available categories:");
            for (int i = 0; i < categories.Count; i++)
                Console.WriteLine($"  {i}. {categories[i].Name}");

            Console.Write("Enter category number: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int index) && index >= 0 && index < categories.Count)
                return categories[index];

            ShowError("Invalid category selection.");
            return null;
        }

        // Asks user to pick a task by number
        static int AskTaskIndex(Category cat)
        {
            Console.WriteLine($"Tasks in '{cat.Name}':");
            for (int i = 0; i < cat.Tasks.Count; i++)
                Console.WriteLine($"  {i}. {cat.Tasks[i].ToDisplayString()}");

            Console.Write("Enter task number: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int index) && index >= 0 && index < cat.Tasks.Count)
                return index;

            ShowError("Invalid task selection.");
            return -1;
        }

        // Asks user to enter a valid due date
        static DateTime AskDate()
        {
            while (true)
            {
                Console.Write("Due date (dd/MM/yyyy): ");
                string input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None,
                     out DateTime date))
                    return date;

                ShowError("Invalid date. Please use dd/MM/yyyy format.");
            }
        }

        // Prints an error message in red and waits for Enter
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nError: {message}");
            Console.ResetColor();
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}