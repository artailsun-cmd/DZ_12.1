namespace ToDolist
{
    class program
    {
        static List<string> tasks = new List<string>();
        static List<bool> done = new List<bool>();
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Error. Enter number.");
                    continue;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddTask();
                        break;
                    case 2:
                        ViewTasks();
                        break;
                    case 3:
                        MarkOfCompleted();
                        break;
                    case 4:
                        RemoveTask();
                        break;
                    case 5:
                        LoadTask();
                        break;
                    case 6:
                        Console.WriteLine("Exit");
                        return;
                    default:
                        Console.WriteLine("Please try another number.");
                        break;
                }
                Console.WriteLine();
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("My toDoList");
            Console.WriteLine("1. Add Tasks");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Mark of completed");
            Console.WriteLine("4. Delete tasks");
            Console.WriteLine("5. Load tasks");
            Console.WriteLine("6. Exit programe");
        }

        static void AddTask()
        {
            Console.WriteLine("Enter name of your task:");
            string task = Console.ReadLine();

            if (string.IsNullOrEmpty(task))
            {
                Console.WriteLine("Enter name of task");
                return;
            }

            tasks.Add(task);
            done.Add(false);

            Console.WriteLine("Task was added.");

        }

        static void ViewTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Tasks list is empty.");
                return;
            }

            Console.WriteLine("Tasks List: ");
            for (int i = 0; i < tasks.Count; i++)
            {
                string status = done[i] ? "[+]" : "[ ]";
                Console.WriteLine($"{i + 1}. {status} {tasks[i]}");
            }
        }
            static void MarkOfCompleted()
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("Epty task list");
                    return;
                }
                ViewTasks();
                Console.WriteLine("Enter task number: ");

                if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > tasks.Count)
                {
                    Console.WriteLine("Worng task`s number.");
                    return;
                }

                done[index - 1] = true;
                Console.WriteLine("Task marked like 'DONE'.");
            }

            static void RemoveTask()
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("tasks list is empty.");
                    return;
                }

                ViewTasks();
                Console.WriteLine("Enter task number:");

                if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > tasks.Count)
                {
                    Console.WriteLine("Worng task number!");
                    return;
                }

                tasks.RemoveAt(index - 1);

                done.RemoveAt(index - 1);

                Console.WriteLine("Task was deleted.");
            }

            static void LoadTask()
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("List is empty.");
                }

                else
                {
                    Console.WriteLine("Saved task list:");
                    ViewTasks();
                }
            }
        }
    }

