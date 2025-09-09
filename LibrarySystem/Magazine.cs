namespace LibrarySystem;

// 杂志类，继承自图书馆物品基类
public class Magazine : LibraryItem
{
    // 私有只读成员：期号（整数类型，仅初始化时赋值，对应任务3-35要求）
    private readonly int _issueNumber;

    // 公共属性：提供对期号的只读访问
    public int IssueNumber => _issueNumber;

    // 构造函数：继承基类构造函数，同时初始化期号（对应任务3-36要求）
    public Magazine(int id, string title, int issueNumber)
        : base(id, title, ItemType.Magazine)  // 调用基类构造函数，指定物品类型为杂志
    {
        _issueNumber = issueNumber;
    }

    // 实现基类抽象方法：返回杂志详情（包含标题和期号）
    public override string GetDetails()
    {
        return $"杂志 - 编号：{Id}，标题：{Title}，期号：{IssueNumber}";
    }
}