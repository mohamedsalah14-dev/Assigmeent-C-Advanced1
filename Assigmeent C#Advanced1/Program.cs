using System.Collections;

namespace Assigmeent_C_Advanced1
{
    internal class Program
    {
        static void ReverseArrayList(ArrayList list)
        {
            int n = list.Count;
            for (int i = 0; i < n/2; i++)
            { 
            object temp= list[i];
                list[i] = list[n - i - 1];
                list[n - i - 1] = temp;
            }
        }
       static List<int> GetEvenNumbers(List<int> numbers)
        { 
        List<int>Evens = new List<int>();
            foreach (int i in numbers)
            {
                if (i % 2 == 0)
                {
                    Evens.Add(i);
                }
            }
            return Evens;   
        
        }
        static void Main(string[] args)
        {
            #region Part1
            //var range = new Range<int>(10, 20);
            //bool Is = range.IsRange(10);
            //Console.WriteLine(Is);
            //var doublelenght = new Range<double>(10.3, 30.3);
            //double lenght = doublelenght.Lenght();
            //Console.WriteLine(lenght); 
            #endregion
            #region Part2
            //ArrayList list = new ArrayList() { 1, 2, 3, 4 };
            //ReverseArrayList(list);
            //foreach (var i in list)
            //    Console.WriteLine(i); 
            #endregion
            #region Part3
            //List<int> Numbers = new List<int>() {1,2,3,4,5,6,7,8,9 };
            //List<int> Evens = GetEvenNumbers(Numbers);
            //foreach (int i in Evens)    
            //    Console.WriteLine(i);   
            #endregion


        }
    }
}
