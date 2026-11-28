using HostelAllocationSystem.Models;

namespace HostelAllocationSystem.Data
{
    public class FileStorage
    {
        private string studentsPath = "students.txt";
        private string roomsPath = "rooms.txt";

        // Save both lists to text files whenever a change is made
        public void Save(List<Student> students, List<Room> rooms)
        {
            List<string> studentRows = new List<string>();
            foreach (Student s in students)
            {
                string row = s.Name + "," + s.MatricNumber + "," + s.Gender + "," + s.AssignedRoom;
                studentRows.Add(row);
            }
            File.WriteAllLines(studentsPath, studentRows);

            List<string> roomRows = new List<string>();
            foreach (Room r in rooms)
            {
                string row = r.RoomNumber + "," + r.Capacity + "," + r.GenderType;
                roomRows.Add(row);
            }
            File.WriteAllLines(roomsPath, roomRows);
        }

        // Load students when the app starts (returns empty list if no file exists yet)
        public List<Student> LoadStudents()
        {
            List<Student> result = new List<Student>();

            if (!File.Exists(studentsPath))
            {
                return result;
            }

            string[] allLines = File.ReadAllLines(studentsPath);
            foreach (string line in allLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] data = line.Split(',');
                if (data.Length == 4)
                {
                    Student s = new Student(data[0], data[1], data[2]);
                    s.AssignedRoom = data[3];
                    result.Add(s);
                }
            }

            return result;
        }

        // Load rooms when the app starts and ignore any corrupted lines
        public List<Room> LoadRooms()
        {
            List<Room> result = new List<Room>();

            if (!File.Exists(roomsPath))
            {
                return result;
            }

            string[] allLines = File.ReadAllLines(roomsPath);
            foreach (string line in allLines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] data = line.Split(',');
                if (data.Length == 3)
                {
                    bool validNumber = int.TryParse(data[1], out int cap);
                    if (validNumber)
                    {
                        Room r = new Room(data[0], cap, data[2]);
                        result.Add(r);
                    }
                }
            }

            return result;
        }
    }
}