namespace Algorithms.BigO;

/// <summary>
/// 陣列索引取值
/// </summary>
internal class Constant
{
    /// <summary>
    /// 取得指定索引的元素
    /// 時間複雜度O(1)
    /// </summary>
    public int GetElement(int[] numbers, int index)
    {
        return numbers[index];
    }
}
