namespace responsi
{
    // Base class demonstrating Inheritance
    public class Employee
    {
        private string _name;

        // Encapsulation
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
    }

    public class Developer : Employee
    {
        // Encapsulation
        public string Id { get; set; }
        public string StatusKontrak { get; set; }
        public int FiturSelesai { get; set; }
        public int JumlahBug { get; set; }
        public string IdProyek { get; set; }
        public string NamaProyek { get; set; } // For display
    }

    public class Project
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
