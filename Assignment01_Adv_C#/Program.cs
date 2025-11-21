using System.Collections;

namespace Assignment01_Adv_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region question 1
            //Range<int> intRange = new Range<int>(10, 30);

            //Console.WriteLine(intRange.IsInRange(20)); 
            //Console.WriteLine(intRange.IsInRange(5));  
            //Console.WriteLine(intRange.Length());      

            //Range<double> doubleRange = new Range<double>(1.5, 5.2);
            //Console.WriteLine(doubleRange.Length());

            #endregion

            #region question 2
            //ArrayList numbers = new ArrayList() { 1, 2, 3, 4, 5 };

            //ArrayListReverser.ReverseInPlace(numbers);

            //foreach (var x in numbers)
            //    Console.WriteLine(x);
            #endregion

            #region question 3

            //var nums = new List<int> { 1, 2, 3, 4, 5, 6 };

            //var evens = GetEvenNumbers(nums);

            //foreach (var n in evens)
            //    Console.WriteLine(n);

            #endregion

            #region questoin 4
            //FixedSizeList<int> list = new FixedSizeList<int>(3);

            //list.Add(10);
            //list.Add(20);
            //list.Add(30);

            //Console.WriteLine(list.Get(0)); 
            //Console.WriteLine(list.Get(1)); 
            //Console.WriteLine(list.Get(2)); 

            #endregion

            #region question 5
            //string text = "swiss";
            //int index = FirstNonRepeatedCharIndex(text);
            #endregion
        }

        #region GetEvenNumbers method

        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            List<int> evens = new List<int>();

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    evens.Add(num);
                }
            }

            return evens;
        }

        #endregion


        #region FirstNonRepeatedCharIndex method

        public static int FirstNonRepeatedCharIndex(string input)
        {
            Dictionary<char, int> counts = new Dictionary<char, int>();

            
            foreach (char c in input)
            {
                if (counts.ContainsKey(c))
                    counts[c]++;
                else
                    counts[c] = 1;
            }

            
            for (int i = 0; i < input.Length; i++)
            {
                if (counts[input[i]] == 1)
                    return i;
            }

            
            return -1;
        }
        #endregion
    }
}
