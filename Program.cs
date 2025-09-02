namespace _20250902_InterfacesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //!!! interfaces - reference type
            Print(null);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Container1 c1 = new Container1();
            Print(c1);

            double[] source = new double[] { 3.5, -1.6, 9.2 };

            //Print(source);


            TestContainer2 c2 = new TestContainer2(4.1, -5.3, 100.23, -23.07);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;

            Print(c2);

            Console.WriteLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;

            for (int i = 0; i < source.Length; i++)
            {
                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            Array.Sort(source);

            for (int i = 0; i < source.Length; i++)
            {
                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            Person[] people = new Person[]
            {
                new Person() { IPN = 9232112, FirstName = "Ivan", LastName = "Test1" },
                new Person() { IPN = 3233112, FirstName = "Mykola", LastName = "Test1" },
                new Person() { IPN = 2237112, FirstName = "Petro", LastName = "Test1" },
                new Person() { IPN = 1232112, FirstName = "Dmytro", LastName = "Test1" },
            };

            Console.WriteLine("Before:");
            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"{people[i]} ");
            }
            Console.WriteLine();

            Array.Sort(people);            

            Console.WriteLine("After (by IPN):");
            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"{people[i]} ");
            }
            Console.WriteLine();

            Array.Sort(people, new PersonFirstNameComparer());

            Console.WriteLine("After (by FirstName):");
            for (int i = 0; i < people.Length; i++)
            {
                Console.WriteLine($"{people[i]} ");
            }
            Console.WriteLine();

            #region Standart collections

            // 1 List<T>

            List<int> lst1 = new List<int>();

            lst1.Add(987);

            for (int i = 0; i < 4; i++)
            {
                lst1.Add(i + 2);
            }

            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("lst1:");
            for (int i = 0; i < lst1.Count; i++)
            {
                Console.Write($"{lst1[i]} ");
            }
            Console.WriteLine();

            List<int> lst2 = new List<int>(10);

            lst2.Add(987);

            for (int i = 0; i < 4; i++)
            {
                lst2.Add(i + 2);
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("lst2:");
            for (int i = 0; i < lst2.Count; i++)
            {
                Console.Write($"{lst2[i]} ");
            }
            Console.WriteLine();

            lst2.RemoveAt(0);

            lst2.Remove(5);

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("lst2:");
            for (int i = 0; i < lst2.Count; i++)
            {
                Console.Write($"{lst2[i]} ");
            }
            Console.WriteLine();


            Stack<int> s1 = new Stack<int>(lst1);


            s1.Push(145);

            while (s1.Count > 0)
            {
                int current = s1.Pop();
                Console.Write($"{current} ");
            }
            Console.WriteLine();

            Dictionary<long, Person> clients = new Dictionary<long, Person>();

            clients.Add(380673451243, people[0]);
            clients.Add(380683451243, people[1]);
            clients.Add(380503451243, people[2]);
            clients.Add(380663451243, people[3]);

            Person p1 = clients[380503451243];

            Console.WriteLine($"p1: {p1}");

            #endregion

        }

        // interface using
        // c - параметр (змінна), тип якої визначає інтерфейс
        //     ІНТЕРФЕЙСНЕ ПОСИЛАННЯ 
        public static void Print(IContainer c)
        {
            // validation
            if (c == null)
            {
                Console.WriteLine("<Empty>");
                return;
            }

            for (int i = 0; i < c.Size; i++)
            {
                Console.Write($"{c.GetItem(i)} ");
            }
            Console.WriteLine();
        }
    }
}
