using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_.AssignmentOne
{

    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; private set; }
        public T Max { get; private set; }

        // Constructor
        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("Minimum value cannot be greater than maximum value.");

            Min = min;
            Max = max;
        }

        // Check if value in range
        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        // Calculate length (only works for numeric types)
        public double Length()
        {
            try
            {
                // Convert to double for subtraction
                double minVal = Convert.ToDouble(Min);
                double maxVal = Convert.ToDouble(Max);
                return maxVal - minVal;
            }
            catch
            {
                throw new InvalidOperationException("Length() can only be calculated for numeric types.");
            }
        }

        // ToString override
        public override string ToString()
        {
            return $"Range: [{Min} - {Max}]";
        }
    }
}
