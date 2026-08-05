namespace _20260805_TypesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Entry point

            Console.WriteLine("Hello, World!");

            #region ---===###   Int types   ###===---

            //short myFirstTestVariable;    // = 0
            short myFirstTestVariable = 0;

            Console.WriteLine($"short.MinValue = {short.MinValue}");
            Console.WriteLine($"short.MaxValue = {short.MaxValue}");

            myFirstTestVariable = 20000;
            //myFirstTestVariable = (short)(myFirstTestVariable + (short)(20000));

            myFirstTestVariable += 20000;

            Console.WriteLine($"myFirstTestVariable = {myFirstTestVariable}");

            byte a = 0;

            Console.WriteLine();

            //checked
            {
                for (int i = 0; i < 300; i++)
                {
                    a++;    // a = a + 1
                            //a += 5;
                    Console.Write($"{a} ");
                }
                Console.WriteLine();
            }

            // <long> = <int>
            long b1 = 321;
            // <long> = <long>
            long b2 = 321L;

            //int c1 = 321L;
            int c2 = (int)b2;

            #endregion

            float f1 = 123.2345f;

            double d1 = 65.981;

            float test = 0.0f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;
            test += 0.1f;

            Console.WriteLine($"test = {test}");

            float expectedTest = 1.0f;

            if (test == expectedTest)
            {
                Console.WriteLine($"{test} == {expectedTest}");
            }
            else
            {
                Console.WriteLine($"{test} != {expectedTest}");
            }

            const float EPS = 0.001f;

            Console.ForegroundColor = ConsoleColor.Red;
            if (Math.Abs(test - expectedTest) < EPS)
            {
                Console.WriteLine($"{test} == {expectedTest}");
            }
            else
            {
                Console.WriteLine($"{test} != {expectedTest}");
            }

            // Math.Pow

            #region ---===###   Bool type   ###===---

            bool flag1 = false;

            if (flag1)
            {

            }

            #endregion

            string s1 = "test_test_123";

            s1 = s1.Replace('s', '#');

            string s2 = s1.Replace('s', '#');

            string s3 = s1.ToUpper();

            Console.WriteLine($"s1 = {s1}");
            Console.WriteLine($"s2 = {s2}");
            Console.WriteLine($"s3 = {s3}");
        }
    }
}
