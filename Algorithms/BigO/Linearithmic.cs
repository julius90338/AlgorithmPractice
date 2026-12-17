namespace Algorithms.BigO;

public class Linearithmic
{
    public int[] Merge(int[] left, int[] right)
    {
        int[] result = new int[left.Length + right.Length];
        int lindex = 0, rindex = 0, resultIndex = 0;
        while (lindex < left.Length && rindex < right.Length)
        {
            if (left[lindex] <= right[rindex])
            {
                result[resultIndex] = left[lindex];
                lindex++;
                resultIndex++;
            }
            else
            {
                result[resultIndex] = right[rindex];
                rindex++;
                resultIndex++;
            }
        }
        while (lindex < left.Length)
        {
            result[resultIndex] = left[lindex];
            lindex++;
            resultIndex++;
        }
        while (rindex < right.Length)
        {
            result[resultIndex] = right[rindex];
            rindex++;
            resultIndex++;
        }
        return result;
    }
}
