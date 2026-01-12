namespace Module12hw
{
    internal class Firm
    {
        public string Name { get; set; }
        public DateTime FoundationDate { get; set; }
        public string BusinessProfile { get; set; }
        public string DirectorFullName { get; set; }
        public int EmployeesCount { get; set; }
        public string Address { get; set; }

        public override string ToString()
        {
            return Name + ", " + BusinessProfile + ", " + DirectorFullName + ", " + EmployeesCount + ", " + Address;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            List<Firm> firms = new List<Firm>()
            {
                new Firm
                {
                    Name = "Whole Foods Market",
                    FoundationDate = new DateTime(1980, 9, 20),
                    BusinessProfile = "Retail",
                    DirectorFullName = "Jason Buechel",
                    EmployeesCount = 105000,
                    Address = "Austin, Texas, USA"
                },
                new Firm
                {
                    Name = "Co-op Food London",
                    FoundationDate = new DateTime(1844, 12, 21),
                    BusinessProfile = "Retail",
                    DirectorFullName = "Shirine Khoury-Haq",
                    EmployeesCount = 57000,
                    Address = "London"
                },
                new Firm
                {
                    Name = "Global Food Marketing Group",
                    FoundationDate = new DateTime(2015, 5, 12),
                    BusinessProfile = "Marketing",
                    DirectorFullName = "Sarah White",
                    EmployeesCount = 145,
                    Address = "Chicago, USA"
                },
                new Firm
                {
                    Name = "Food IT Solutions",
                    FoundationDate = new DateTime(2019, 3, 1),
                    BusinessProfile = "IT",
                    DirectorFullName = "Robert Cook",
                    EmployeesCount = 210,
                    Address = "San Francisco, USA"
                },
                new Firm
                {
                    Name = "Fresh Food Tech",
                    FoundationDate = new DateTime(2025, 9, 11),
                    BusinessProfile = "IT",
                    DirectorFullName = "Michael Green",
                    EmployeesCount = 45,
                    Address = "Seattle, USA"
                },
                new Firm
                {

                    Name = "White Food Systems",

                    FoundationDate = new DateTime(2020, 1, 15),
                    BusinessProfile = "IT",
                    DirectorFullName = "Anna Black",
                    EmployeesCount = 120,
                    Address = "New York, USA"
                },
                new Firm
                {
                    Name = "Foodies Creative",
                    FoundationDate = new DateTime(2022, 11, 10),
                    BusinessProfile = "Marketing",
                    DirectorFullName = "John White",
                    EmployeesCount = 85,
                    Address = "London"
                }
            };


            var filmQuery =
                from firm in firms
                select firm;

            Console.WriteLine("filmQuery");
            foreach (var firm in filmQuery)
            {
                Console.WriteLine(firm);
            }

            var foodQuery =
                from firm in firms
                where firm.Name.Contains("Food")
                select firm;

            Console.WriteLine("\nfoodQuery");
            foreach (var firm in foodQuery)
            {
                Console.WriteLine(firm);
            }

            var marketingQuery =
                from firm in firms
                where firm.BusinessProfile == "Marketing"
                select firm;

            Console.WriteLine("\nmarketingQuery");
            foreach (var firm in marketingQuery)
            {
                Console.WriteLine(firm);
            }

            var marketingOrItQuery =
                from firm in firms
                where firm.BusinessProfile == "Marketing"
                   || firm.BusinessProfile == "IT"
                select firm;

            Console.WriteLine("\nmarketingOrItQuery");
            foreach (var firm in marketingOrItQuery)
            {
                Console.WriteLine(firm);
            }

            var moreThan100Query =
                from firm in firms
                where firm.EmployeesCount > 100
                select firm;

            Console.WriteLine("\nmoreThan100Query");
            foreach (var firm in moreThan100Query)
            {
                Console.WriteLine(firm);
            }

            var from100to300Query =
                from firm in firms
                where firm.EmployeesCount >= 100
                   && firm.EmployeesCount <= 300
                select firm;

            Console.WriteLine("\nfrom100to300Query");
            foreach (var firm in from100to300Query)
            {
                Console.WriteLine(firm);
            }

            var londonQuery =
                from firm in firms
                where firm.Address == "London"
                select firm;

            Console.WriteLine("\nlondonQuery");
            foreach (var firm in londonQuery)
            {
                Console.WriteLine(firm);
            }

            var directorWhiteQuery =
                from firm in firms
                where firm.DirectorFullName.Contains("White")
                select firm;

            Console.WriteLine("\ndirectorWhiteQuery");
            foreach (var firm in directorWhiteQuery)
            {
                Console.WriteLine(firm);
            }

            var olderThan2YearsQuery =
                from firm in firms
                where (DateTime.Now - firm.FoundationDate).Days > 365 * 2
                select firm;

            Console.WriteLine("\nolderThan2YearsQuery");
            foreach (var firm in olderThan2YearsQuery)
            {
                Console.WriteLine(firm);
            }

            var founded123DaysQuery =
                from firm in firms
                where (DateTime.Now - firm.FoundationDate).Days == 123
                select firm;

            Console.WriteLine("\nfounded123DaysQuery");
            foreach (var firm in founded123DaysQuery)
            {
                Console.WriteLine(firm);
            }

            var blackDirectorWhiteNameQuery =
                from firm in firms
                where firm.DirectorFullName.Contains("Black")
                   && firm.Name.Contains("White")
                select firm;

            Console.WriteLine("\nblackDirectorWhiteNameQuery");
            foreach (var firm in blackDirectorWhiteNameQuery)
            {
                Console.WriteLine(firm);
            }
        }
    }
}

