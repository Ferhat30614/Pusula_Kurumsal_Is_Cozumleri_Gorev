using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PusulaGorev
{
    public static class MaxIncreasingSubArrayAsJson
    {
        public static string maxIncreasingSubArrayAsJson(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                return JsonSerializer.Serialize(new List<int>());

            var bestSubarray = new List<int>();
            int bestSum = int.MinValue;

            var current = new List<int> { numbers[0] };
            int currentSum = numbers[0];

            for (int i = 1; i < numbers.Count; i++)
            {
                if (numbers[i] > numbers[i - 1]) 
                {
                    current.Add(numbers[i]);
                    currentSum += numbers[i];
                }
                else
                {

                    if (currentSum > bestSum)
                    {
                        bestSum = currentSum;
                        bestSubarray = new List<int>(current);
                    }

                    current.Clear();
                    current.Add(numbers[i]);
                    currentSum = numbers[i];
                }
            }

            if (currentSum > bestSum)
            {
                bestSubarray = new List<int>(current);
            }

            return JsonSerializer.Serialize(bestSubarray);
        }
    }
}
