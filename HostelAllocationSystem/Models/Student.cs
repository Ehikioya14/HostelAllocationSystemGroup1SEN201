namespace HostelAllocationSystem.Models
{
    public class Student
    {
        public string Name { get; set; }
        public string MatricNumber { get; set; }
        public string Gender { get; set; }
        public string AssignedRoom { get; set; }

        public Student(string name, string matricNumber, string gender)
        {
            Name = name;
            MatricNumber = matricNumber;
            Gender = gender;
            AssignedRoom = "None";
        }
    }
}