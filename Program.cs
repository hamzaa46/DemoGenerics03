using System.Collections;

namespace DemoGenerics03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Hash Table 

            //Hashtable PhoneBook = new Hashtable(new StringEqualityComparer());
            //{


            //    PhoneBook.Add("Mona", 111);
            //    PhoneBook.Add("Amr", 333);
            //    PhoneBook.Add("Sara", 222);
            //};

            #region Introduction to Hashtable
            // loop by key

            //foreach (string name in PhoneBook.Keys)
            //{
            //    Console.WriteLine($"Key: {name}");
            //}

            // loop by value

            //foreach (int number in PhoneBook.Values)
            //{
            //    Console.WriteLine($"Value: {number}");
            //}

            //foreach (DictionaryEntry item in PhoneBook)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}

            //PhoneBook.Add("Mona", 100);
            // //PhoneBook.Add(null,222);   // key cannot be null
            //// PhoneBook.Add("Rana", null); // value can be null
            //PhoneBook.Add("Ahmed", 222);
            #endregion


            #region Indexers

            //Console.WriteLine(PhoneBook["Mona"]); // access value by key

            //PhoneBook["Mona"] = 999; // update value

            //Console.WriteLine(PhoneBook["Mona"]);


            //for(int i = 0; i <PhoneBook.Count; i++)
            //{

            //    Console.WriteLine(PhoneBook[i]); 
            //    // this will not work, as Hashtable does not support indexers by integer
            //}
            #endregion

            #region Addd Element
            //PhoneBook.Add("mona", 500); 

            //PhoneBook.Add("Mona", 500); // Error: Duplicate key

            //if (!PhoneBook.ContainsKey("Mona"))
            //{
            //    PhoneBook.Add("Mona", 500); // Safe to add
            //}
            //else
            //{
            //    Console.WriteLine("Sorry The Key Has Already Add");
            //}


            #endregion
            #endregion

            #region Dictionary
            //Dictionary<string, int> PhoneBook = new Dictionary<string, int>()
            //{
            //    { "Mona", 111 },
            //    { "Ali", 333},
            //    { "Salma", 222 }
            //};
            #region Introduction to Dictionary
            //foreach (KeyValuePair<string, int> item in PhoneBook)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}

            //foreach (string name in PhoneBook.Keys)
            //{
            //    Console.WriteLine($"Key: {name}");
            //}

            //foreach (int number in PhoneBook.Values)
            //{
            //    Console.WriteLine($"Value: {number}");
            //}

            #endregion

            #region Indexers
            //Console.WriteLine(PhoneBook["Mona"]); //Get value by key

            //PhoneBook["Mona"] = 999; // Update value
            //Console.WriteLine(PhoneBook["Mona"]); // Display updated value

            //PhoneBook["Rana"] = 500; 
            //Console.WriteLine(PhoneBook["Rana"]); 

            //bool Result = PhoneBook.TryGetValue("Rana", out int Number);
            //Console.WriteLine(Result); //false (if key not found)
            //Console.WriteLine(Number); // 0 (default value for int)

            //if (PhoneBook.ContainsKey("lala"))
            //{
            //    Console.WriteLine(PhoneBook["lala"]);
            //}
            //else
            //{
            //    Console.WriteLine("Key does not exist");
            //}

            #endregion
            #region Example 01

            //KeyValuePair<string, int>[] Array =
            //{
            //    new("mona", 1234),
            //    new("Ali", 333),
            //    new("Salma", 222)
            //};

            //PhoneBook = new Dictionary<string, int>(Array,new StringEqualityComparer());
            //PhoneBook.Add("Mona", 500);

            //foreach (var item in PhoneBook)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}

            #endregion

            #region Example 02

            //Employee employee01 = new Employee(1, "Mona", 1000);
            //Employee employee02 = new Employee(2, "Ali", 2000);
            //Employee employee03 = new Employee(3, "Salma", 3000);
            //Employee employee04 = new Employee(3, "Salma", 3000);


            //Dictionary<Employee, string> Employees = new Dictionary<Employee, string>(new StringEqualityComparer())
            //{
            //    [employee01] = "First",
            //    [employee02] = "Second",
            //    [employee03] = "Third",
            //};

            //Employees.Add(employee04, "Fourth");

            //foreach (var item in Employees)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}
            #endregion
            #endregion

            #region SortedDictionary

            #region Example 01
            //SortedDictionary<string, int> PhoneBook = new SortedDictionary<string, int>(new StringComparer())
            //{
            //    ["Omar"] = 111,
            //    ["Ali"] = 333,
            //    ["Salma"] = 222,
            //    ["Rawan"] = 444,
            //    ["Yassmin"] = 555

            //};

            //foreach (var item in PhoneBook)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}



            #endregion

            #region Example 02

            //Employee employee01 = new Employee(1, "Mona", 1000);
            //Employee employee02 = new Employee(2, "Ali", 2000);
            //Employee employee03 = new Employee(3, "Salma", 3000);
            ////Employee employee04 = new Employee(3, "Salma", 3000);


            //SortedDictionary<Employee, string> Employees = new SortedDictionary<Employee, string>(new EmployeeNameComparer())
            //{ 
            //    [employee01] = "First",
            //    [employee02] = "Second",
            //    [employee03] = "Third",
            //};
            //foreach (var item in Employees)
            //{
            //    Console.WriteLine($"\nKey: {item.Key}, Value: {item.Value}");
            //}

            #endregion

            #endregion

            #region SortedSet

            //SortedList<string, int> PhoneBook = new SortedList<string, int>()
            //{
            //    ["Omar"] = 111,
            //    ["Ali"] = 333,
            //    ["Salma"] = 222,
            //    ["Rawan"] = 444,
            //    ["Yassmin"] = 555

            //};
            //int number = PhoneBook.GetValueAtIndex(2); // Get value at index 2
            //string key = PhoneBook.GetKeyAtIndex(2); // Get key at index 2
            //Console.WriteLine($"Value at index 2: {number}"); // Output: Value at index 2: 222
            //Console.WriteLine($"Key at index 2: {key}"); // Output: Key at index 2: Salma
            //foreach(var item in PhoneBook)
            //{
            //    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
            //}

            #endregion

            #region HashSet
            #region Example 01
            //HashSet<string> Names = new HashSet<string>(new StringEqualityComparer());

            //    Names.Add("Ahmed");
            //    Names.Add("Ali");
            //    Names.Add("Mona");
            //    Names.Add("mona");


            //foreach (string item in Names)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Example 02

            //HashSet<Employee> Employees = new HashSet<Employee>()
            //{
            //    new Employee(1, "Mona", 1000),
            //    new Employee(2, "Ali", 2000),
            //    new Employee(3, "Salma", 3000),
            //    new Employee(3, "Salma", 3000) 
            //};

            //foreach (var item in Employees)
            //{
            //    Console.WriteLine(item);
            //}





            #endregion
            
            #region Example 03

            HashSet<Car> cars = new HashSet<Car>();
            cars.Add(new Car(10, "Camry", 2020));
            cars.Add(new Car(20, "Corolla", 2021));
            cars.Add(new Car(30, "Civic", 2022));
            cars.Add(new Car(10, "Camry", 2020)); 
            cars.Add(new Car(40, "Accord", 2023));


            foreach (var item in cars)
            {
                Console.WriteLine(item);
            }

            #endregion
            #endregion
        }
    }
}
