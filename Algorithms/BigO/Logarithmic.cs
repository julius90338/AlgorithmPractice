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
        int result = -1;
        int left = 0;
        int right = numbers.Length - 1;
        int mid = right / 2;

        while (left <= right)
        {
            if (numbers[mid] == target)
            {
                result = mid;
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
