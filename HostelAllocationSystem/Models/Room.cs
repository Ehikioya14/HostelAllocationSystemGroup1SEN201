namespace HostelAllocationSystem.Models
{
    public class Room
    {
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }
        public string GenderType { get; set; }
        public int Occupants { get; set; }

        public Room(string roomNumber, int capacity, string genderType)
        {
            RoomNumber = roomNumber;
            Capacity = capacity;
            GenderType = genderType;
            Occupants = 0;
        }

        public bool IsFull()
        {
            return Occupants >= Capacity;
        }

        public int AvailableSpaces()
        {
            return Capacity - Occupants;
        }
    }
}