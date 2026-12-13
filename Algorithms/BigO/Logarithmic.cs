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

            if (right - left <= 1)
            {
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

                result = -1;
                break;
            }

            if (numbers[mid] < target)
            {
                left = mid + 1;
                mid = left + (right - left) / 2;
                continue;
            }

            if (numbers[mid] > target)
            {
                right = mid - 1;
                mid = left + (right - left) / 2;
                continue;
            }
        }


        
        return result;
    }
}
