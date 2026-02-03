using System;

namespace Task1_C___DEPI_
{
    internal class Program
    {
        class Person
        {
            public string Name;
        }

        static void Main(string[] args) 
        {
            #region q1
            //Console.Write("Enter a Number: ");
            //int x = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"The Number is {x}");
            #endregion

            #region q2

            //string s1 = "abc123";
            //int num = int.Parse(s1);
            //Console.WriteLine(num);

            //The program will throw a FormatException because the string
            //contains non - numeric characters, so it cannot be converted to an integer.

            #endregion

            #region q3
            //float x = 2.3f;
            //float y = 41.8f;
            //float Result = x + y;
            //Console.WriteLine(Result);
            #endregion

            #region q4
            //string text = "Muhamed Ashraf";
            //string substring = text.Substring(1, 5);
            //Console.WriteLine(substring);
            #endregion

            #region q5
            //int x = 10;
            //int y = x;
            //y = 30;

            //Console.WriteLine("x = " + x);
            //Console.WriteLine("y = " + y);

            // x copy in y and then y assign to 30 , not affected on x

            #endregion

            #region q6
            //Person p1 = new Person();
            //p1.Name = "muhamed";

            //Person p2 = p1; 

            //p2.Name = "Ashraf";

            //Console.WriteLine("p1.Name = " + p1.Name);
            //Console.WriteLine("p2.Name = " + p2.Name);

            #endregion

            #region q7
            //Console.Write("Enter first string: ");
            //string s1 = Console.ReadLine();

            //Console.Write("Enter second string: ");
            //string s2 = Console.ReadLine();

            //string combined = s1 + s2;
            //Console.WriteLine(combined);

            #endregion

            #region q8
            //int d;
            //d = Convert.ToInt32(!(30 < 20));
            //Console.WriteLine(d);

            //b)A value 1 will be assigned to d.    correct

            #endregion

            #region q9
            Console.WriteLine(13 / 2 + " " + 13 % 2);

            //d) 6 1     13/2 --> 6 (int)  

            #endregion

            #region q10

            //d) 7 7

            #endregion
        }
    }
}
