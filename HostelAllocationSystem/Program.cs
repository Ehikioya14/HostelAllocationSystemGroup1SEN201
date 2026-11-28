using HostelAllocationSystem.Data;
using HostelAllocationSystem.Models;
using HostelAllocationSystem.Services;

namespace HostelAllocationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AllocationService service = new AllocationService();
            FileStorage storage = new FileStorage();

            // Load any saved data from previous runs
            List<Student> savedStudents = storage.LoadStudents();
            List<Room> savedRooms = storage.LoadRooms();
            service.SetData(savedStudents, savedRooms);

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("=== HOSTEL ALLOCATION SYSTEM ===");
                Console.WriteLine("1. Register Student");
                Console.WriteLine("2. Add Room");
                Console.WriteLine("3. View All Students");
                Console.WriteLine("4. View All Rooms");
                Console.WriteLine("5. View Available Rooms");
                Console.WriteLine("6. Allocate Room to Student");
                Console.WriteLine("7. Deallocate Student from Room");
                Console.WriteLine("8. View Occupancy Summary");
                Console.WriteLine("9. Save and Exit");
                Console.Write("Choose an option (1-9): ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice.Trim())
                {
                    case "1":
                        HandleRegisterStudent(service, storage);
                        break;
                    case "2":
                        HandleAddRoom(service, storage);
                        break;
                    case "3":
                        ShowAllStudents(service);
                        break;
                    case "4":
                        ShowAllRooms(service);
                        break;
                    case "5":
                        ShowAvailableRooms(service);
                        break;
                    case "6":
                        HandleAllocateRoom(service, storage);
                        break;
                    case "7":
                        HandleDeallocate(service, storage);
                        break;
                    case "8":
                        ShowSummary(service);
                        break;
                    case "9":
                        storage.Save(service.GetAllStudents(), service.GetAllRooms());
                        Console.WriteLine("Data saved. Goodbye!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter a number between 1 and 9.");
                        break;
                }
            }
        }

        static void HandleRegisterStudent(AllocationService service, FileStorage storage)
        {
            Console.Write("Enter student full name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter matric number: ");
            string matric = Console.ReadLine() ?? "";

            Console.Write("Enter gender (Male/Female): ");
            string gender = Console.ReadLine() ?? "";

            string result = service.RegisterStudent(name, matric, gender.Trim());
            Console.WriteLine(result);

            if (result.StartsWith("SUCCESS"))
            {
                storage.Save(service.GetAllStudents(), service.GetAllRooms());
            }
        }

        static void HandleAddRoom(AllocationService service, FileStorage storage)
        {
            Console.Write("Enter room number (e.g., A101): ");
            string roomNo = Console.ReadLine() ?? "";

            Console.Write("Enter room capacity: ");
            string capInput = Console.ReadLine() ?? "";
            bool isNumber = int.TryParse(capInput.Trim(), out int capacity);

            if (!isNumber)
            {
                Console.WriteLine("ERROR: Capacity must be a valid whole number.");
                return;
            }

            Console.Write("Enter room gender type (Male/Female): ");
            string genderType = Console.ReadLine() ?? "";

            string result = service.AddRoom(roomNo, capacity, genderType.Trim());
            Console.WriteLine(result);

            if (result.StartsWith("SUCCESS"))
            {
                storage.Save(service.GetAllStudents(), service.GetAllRooms());
            }
        }

        static void ShowAllStudents(AllocationService service)
        {
            List<Student> students = service.GetAllStudents();

            if (students.Count == 0)
            {
                Console.WriteLine("No students registered yet.");
                return;
            }

            Console.WriteLine("--- REGISTERED STUDENTS ---");
            foreach (Student s in students)
            {
                Console.WriteLine(s.MatricNumber + " | " + s.Name + " | " + s.Gender + " | Room: " + s.AssignedRoom);
            }
        }

        static void ShowAllRooms(AllocationService service)
        {
            List<Room> rooms = service.GetAllRooms();

            if (rooms.Count == 0)
            {
                Console.WriteLine("No rooms added yet.");
                return;
            }

            Console.WriteLine("--- ALL ROOMS ---");
            foreach (Room r in rooms)
            {
                string status = r.IsFull() ? "FULL" : "Available";
                Console.WriteLine("Room " + r.RoomNumber + " | " + r.GenderType + " | " + r.Occupants + "/" + r.Capacity + " | " + status);
            }
        }

        static void ShowAvailableRooms(AllocationService service)
        {
            List<Room> openRooms = service.GetAvailableRooms();

            if (openRooms.Count == 0)
            {
                Console.WriteLine("No available rooms at the moment.");
                return;
            }

            Console.WriteLine("--- AVAILABLE ROOMS ---");
            foreach (Room r in openRooms)
            {
                int spacesLeft = r.Capacity - r.Occupants;
                Console.WriteLine("Room " + r.RoomNumber + " | " + r.GenderType + " | " + spacesLeft + " space(s) left");
            }
        }

        static void HandleAllocateRoom(AllocationService service, FileStorage storage)
        {
            Console.Write("Enter student matric number: ");
            string matric = Console.ReadLine() ?? "";

            Console.Write("Enter room number: ");
            string roomNo = Console.ReadLine() ?? "";

            string result = service.AllocateRoom(matric, roomNo);
            Console.WriteLine(result);

            if (result.StartsWith("SUCCESS"))
            {
                storage.Save(service.GetAllStudents(), service.GetAllRooms());
            }
        }

        static void HandleDeallocate(AllocationService service, FileStorage storage)
        {
            Console.Write("Enter student matric number to remove from room: ");
            string matric = Console.ReadLine() ?? "";

            string result = service.Deallocate(matric);
            Console.WriteLine(result);

            if (result.StartsWith("SUCCESS"))
            {
                storage.Save(service.GetAllStudents(), service.GetAllRooms());
            }
        }

        static void ShowSummary(AllocationService service)
        {
            int totalStudents = service.GetAllStudents().Count;
            int totalRooms = service.GetAllRooms().Count;
            int totalCapacity = service.TotalCapacity();
            int totalOccupants = service.TotalOccupants();
            int spacesAvailable = totalCapacity - totalOccupants;

            Console.WriteLine("--- OCCUPANCY SUMMARY ---");
            Console.WriteLine("Total Registered Students: " + totalStudents);
            Console.WriteLine("Total Rooms: " + totalRooms);
            Console.WriteLine("Total Bed Spaces: " + totalCapacity);
            Console.WriteLine("Occupied Spaces: " + totalOccupants);
            Console.WriteLine("Available Spaces: " + spacesAvailable);
        }
    }
}