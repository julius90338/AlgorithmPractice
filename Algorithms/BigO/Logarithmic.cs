namespace Algorithms.BigO;

/// <summary>
/// 二元搜尋
/// </summary>
public class Logarithmic
{
    /// <summary>
    /// 二元搜尋
    /// </summary>
    public int BinarySearch(int[] numbers, int target)
    {
        if (numbers.Length == 0)
        {
            return -1;
        }


        int result;
        int left = 0;
        int right = numbers.Length - 1;
        int mid = right / 2;

        while (true)
        {
            if (numbers[mid] == target)
            {
                result = mid; 
                break;
            }

            if (numbers[left] == target)
            {
                result = left;
                break;
            }

            if (numbers[right] == target)
            {
                result = right;
                break;
            }

            if (right - left <= 1)
            {
                result = -1;
                break;
            }

            if (numbers[mid] < target)
            {
                left = mid;
                mid = (right + left) / 2;
            }

            if (numbers[mid] > target)
            {
                right = mid;
                mid = (right + left) / 2;
            }
        }


        
        return result;
    }
}
