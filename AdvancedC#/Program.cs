using AdvancedC_.AssignmentOne;
using AdvancedC_.Example01;
using AdvancedC_.Example02;

namespace AdvancedC_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region first example using generics (int)

            //int A = 10;
            //int B = 20;
            //Console.WriteLine($" A = {A}"); //10
            //Console.WriteLine($" B = {B}"); //20

            //Console.WriteLine("====================================");

            //Helper.Swap(ref A, ref B); // A = 20, B = 10
            //Console.WriteLine($" A = {A}"); //20
            //Console.WriteLine($" B = {B}"); //10

            #endregion

            //Console.WriteLine("====================================");

            #region secound example using generics (decimal)
            //decimal M = 10.5m;
            //decimal L = 20.5m;
            //Console.WriteLine($" M = {M}"); //10.5
            //Console.WriteLine($" L = {L}"); //20.5

            ////Helper.Swap(ref M, ref L); // M = 20.5, L = 10.5 //invalid code
            //////الكود ده مش هيشتغل لان Helper.Swap بياخد int فقط

            //Console.WriteLine("====================================");

            //Helper.Swap(ref M, ref L); // A = 20.5, B = 10.5 // valid code
            //Console.WriteLine($" M = {M}"); //20.5
            //Console.WriteLine($" L = {L}"); //10.5
            ////هنا الكود اشتغل لاننا استخدمنا decimal بدل int

            #endregion

            //Console.WriteLine("====================================");

            #region third example using generics (Point)
            //Point p01 = new Point(10, 20);
            //Point p02 = new Point(30, 40);

            //Console.WriteLine($" Point = {p01}"); // Point [X=10, Y=20]
            //Console.WriteLine($" Point = {p02}"); // Point [X=30, Y=40]

            //Console.WriteLine("====================================");

            //Helper.Swap(ref p01, ref p02); // p01 = Point [X=30, Y=40], p02 = Point [X=10, Y=20]
            //Console.WriteLine($" Point = {p01}"); // Point [X=30, Y=40]
            //Console.WriteLine($" Point = {p02}"); // Point [X=10, Y=20]

            #endregion

            //Console.WriteLine("====================================");

            #region fourth example using generics (string)
            //في حاله ان  ال //Generics type Helper<T> معرف في الكلاس Helper
            //هقدر استخدمه كده
            //int A = 10;
            //int B = 20;

            //Helper<int>.Swap(ref A, ref B); // A = 20, B = 10
            //Console.WriteLine($" A = {A}"); //20
            //Console.WriteLine($" B = {B}"); //10
            #endregion

            //Console.WriteLine("====================================");

            #region fifth example The system can handle any type of data (swap <T>) 

            //Helper.print<string>("Hello World");
            //Helper.print<int>(100);
            //Helper.print<decimal>(100.5m);

            #endregion

            //Console.WriteLine("====================================");         

            #region sixth example using generics (searching)
            // في حاله ان  ال //Generics type Helper<T> معرف في الكلاس Helper
            // هقدر استخدمه كده مع Array of int

            //int[] number = { 1, 2,3,4,5,6,7,8,9,10 };
            //int value = 5;
            //int index = Helper.LinearSearch(number, value);
            //Console.WriteLine($"index of {value} is {index}"); // Output: "index of 5 is 4"

            //Console.WriteLine("====================================");

            // في حاله ان  ال //Generics type Helper<T> معرف في الكلاس Helper
            // هقدر استخدمه كده مع Array of string

            //string[] names = { "Mohamed", "Yasser", "Amr", "Ali" };
            //string value = "Amr";
            //int index = Helper.LinearSearch(names, value);
            //Console.WriteLine($"index of {value} is {index}"); // Output: "Found Amr at index 2"


            //Console.WriteLine("====================================");

            ////Array of Point 
            //Point[] points = { 
            //    new Point(10, 20),
            //    new Point(30, 40), 
            //    new Point(50, 60) 
            //};



            #endregion

            //Console.WriteLine("====================================");

            #region User Defined Struct

            //Employee employee01 = new Employee(1, "Mohamed", 5000.00m);
            //Employee employee02 = new Employee(1, "Mohamed", 5000.00m);

            //if (employee01 == employee02) //not valid code because Employee is a user-defined struct 
            //                              //عشان الكود يشتغل لان اعمل overloading for Operator 
            //    Console.WriteLine("Employees are equal");
            //else
            //    Console.WriteLine("Employees are not equal");


            #endregion

            //Console.WriteLine("====================================");


            //This is Aassignment One C# Advanced
            //This is the main program to test the Range<T> class
            // Create instances of Range<T> with different types
            // Note: T must implement IComparable<T> for comparison
            // Example with int, double, and string
            // Range of integers
            Range<int> intRange = new Range<int>(10, 20);
            Console.WriteLine(intRange); // Range: [10 - 20]
            Console.WriteLine("Is 15 in range? " + intRange.IsInRange(15)); // True
            Console.WriteLine("Length: " + intRange.Length()); // 10

            // Range of doubles
            Range<double> doubleRange = new Range<double>(5.5, 10.2);
            Console.WriteLine(doubleRange); // Range: [5.5 - 10.2]
            Console.WriteLine("Is 8.8 in range? " + doubleRange.IsInRange(8.8)); // True
            Console.WriteLine("Length: " + doubleRange.Length()); // 4.7

            // Range of strings
            Range<string> stringRange = new Range<string>("Apple", "Orange");
            Console.WriteLine(stringRange); // Range: [Apple - Orange]
            Console.WriteLine("Is 'Banana' in range? " + stringRange.IsInRange("Banana")); // True
                                                                                                // stringRange.Length(); ❌ هيعمل exception لأن مش نوع رقمي


        }
    }
}
