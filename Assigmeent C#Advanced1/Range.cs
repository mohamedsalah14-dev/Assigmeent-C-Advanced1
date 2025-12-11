using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigmeent_C_Advanced1
{
    internal class Range<T> where T: IComparable<T>
    {
        

        public T Min { get; set; }
        public T Max { get; set; }
        public Range(T min, T max)
        {
            
            Min = min;
            Max = max;
        }
        public  bool IsRange(T Value)
        { 
        return Value.CompareTo(Min)>=0 && Value.CompareTo(Max)<=0;

        }
        public int Lenght()
        {
            return (dynamic)Max - (dynamic)Min;
        }

        public int CompareTo(T? other)
        {
            throw new NotImplementedException();
        }
    }
}
