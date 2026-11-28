using HostelAllocationSystem.Models;

namespace HostelAllocationSystem.Services
{
    public class AllocationService
    {
        private List<Student> students = new List<Student>();
        private List<Room> rooms = new List<Room>();

        public List<Student> GetAllStudents()
        {
            return students;
        }

        public List<Room> GetAllRooms()
        {
            return rooms;
        }

        // Helper to look up a student by matric number without repeating the loop
        private Student? FindStudentByMatric(string matric)
        {
            foreach (Student s in students)
            {
                if (s.MatricNumber == matric)
                {
                    return s;
                }
            }

            return null;
        }

        // Helper to look up a room by its room number
        private Room? FindRoomByNumber(string roomNumber)
        {
            foreach (Room r in rooms)
            {
                if (r.RoomNumber == roomNumber)
                {
                    return r;
                }
            }

            return null;
        }

        // Loads saved records at startup and recalculates each room's occupant count
        public void SetData(List<Student> loadedStudents, List<Room> loadedRooms)
        {
            students = loadedStudents;
            rooms = loadedRooms;

            // Reset counts first before recounting from student records
            foreach (Room room in rooms)
            {
                room.Occupants = 0;
            }

            foreach (Student student in students)
            {
                if (student.AssignedRoom != "None")
                {
                    Room? assigned = FindRoomByNumber(student.AssignedRoom);

                    if (assigned != null)
                    {
                        assigned.Occupants++;
                    }
                    else
                    {
                        // Clear invalid room reference if that room no longer exists
                        student.AssignedRoom = "None";
                    }
                }
            }
        }

        public string RegisterStudent(string name, string matric, string gender)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "ERROR: Name cannot be empty.";
            }

            if (string.IsNullOrWhiteSpace(matric))
            {
                return "ERROR: Matric number cannot be empty.";
            }

            string cleanName = name.Trim();
            string cleanMatric = matric.Trim();

            // Block commas because FileStorage uses comma-separated text files
            if (cleanName.Contains(',') || cleanMatric.Contains(','))
            {
                return "ERROR: Commas are not allowed.";
            }

            if (gender != "Male" && gender != "Female")
            {
                return "ERROR: Gender must be Male or Female.";
            }

            if (FindStudentByMatric(cleanMatric) != null)
            {
                return "ERROR: A student with this matric number already exists.";
            }

            Student newStudent = new Student(cleanName, cleanMatric, gender);
            students.Add(newStudent);

            return "SUCCESS: Student registered.";
        }

        public string AddRoom(string roomNumber, int capacity, string genderType)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                return "ERROR: Room number cannot be empty.";
            }

            string cleanRoomNo = roomNumber.Trim();

            if (cleanRoomNo.Contains(','))
            {
                return "ERROR: Commas are not allowed.";
            }

            if (capacity < 1)
            {
                return "ERROR: Capacity must be at least 1.";
            }

            if (genderType != "Male" && genderType != "Female")
            {
                return "ERROR: Room type must be Male or Female.";
            }

            if (FindRoomByNumber(cleanRoomNo) != null)
            {
                return "ERROR: This room number already exists.";
            }

            Room newRoom = new Room(cleanRoomNo, capacity, genderType);
            rooms.Add(newRoom);

            return "SUCCESS: Room added.";
        }

        public List<Room> GetAvailableRooms()
        {
            List<Room> openRooms = new List<Room>();

            foreach (Room room in rooms)
            {
                if (!room.IsFull())
                {
                    openRooms.Add(room);
                }
            }

            return openRooms;
        }

        public string AllocateRoom(string matric, string roomNumber)
        {
            Student? student = FindStudentByMatric(matric.Trim());
            if (student == null)
            {
                return "ERROR: Student not found.";
            }

            if (student.AssignedRoom != "None")
            {
                return "ERROR: Student already has room " + student.AssignedRoom + ".";
            }

            Room? room = FindRoomByNumber(roomNumber.Trim());
            if (room == null)
            {
                return "ERROR: Room not found.";
            }

            if (room.IsFull())
            {
                return "ERROR: Room is full.";
            }

            if (student.Gender != room.GenderType)
            {
                return "ERROR: Room is for " + room.GenderType + " students only.";
            }

            student.AssignedRoom = room.RoomNumber;
            room.Occupants++;

            return "SUCCESS: " + student.Name + " allocated to room " + room.RoomNumber + ".";
        }

        public string Deallocate(string matric)
        {
            Student? student = FindStudentByMatric(matric.Trim());
            if (student == null)
            {
                return "ERROR: Student not found.";
            }

            if (student.AssignedRoom == "None")
            {
                return "ERROR: Student has no room.";
            }

            Room? currentRoom = FindRoomByNumber(student.AssignedRoom);
            if (currentRoom != null && currentRoom.Occupants > 0)
            {
                currentRoom.Occupants--;
            }

            student.AssignedRoom = "None";
            return "SUCCESS: Student removed from room.";
        }

        public int TotalCapacity()
        {
            int sum = 0;
            foreach (Room room in rooms)
            {
                sum += room.Capacity;
            }
            return sum;
        }

        public int TotalOccupants()
        {
            int sum = 0;
            foreach (Room room in rooms)
            {
                sum += room.Occupants;
            }
            return sum;
        }
    }
}