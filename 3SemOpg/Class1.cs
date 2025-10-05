namespace _3SemOpg
{
    public class Trophy
    {
        private string _competition;
        private int _year;

        public int Id { get; set; }
        public string Competition { get => _competition; 
            set 
            { 
                if (value == null) 
                {
                    throw new ArgumentNullException("Competition cannot be null");
                }
                if (value.Length < 3)
                {
                    throw new ArgumentException("Competition must be at least 3 characters long");
                }
                _competition = value; 
            }    
        }
        public int Year { get => _year; 
            set 
            {
                if (value < 1970 || value > 2025)
                {
                    throw new ArgumentOutOfRangeException("Year must be between 1970 and 2025");
                }
                _year = value;
            } 
        }
        public Trophy(int id, string competition, int year)
        {
            Id = id;
            Competition = competition;
            Year = year;
        }

        public Trophy() : this(0, "Nothing", 1970) { }



        public override string ToString()
        {
            return $"{Id}: {Competition} - {Year}";
        }
    }
}
