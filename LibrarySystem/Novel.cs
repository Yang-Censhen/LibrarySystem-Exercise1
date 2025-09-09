namespace LibrarySystem;

// 小说类，继承自图书馆物品基类
public class Novel : LibraryItem
{
    // 私有只读成员：作者（仅初始化时赋值，对应任务2-24、2-25要求）
    private readonly string _author;

    // 公共属性：提供对作者的只读访问
    public string Author => _author;

    // 构造函数：继承基类构造函数，同时初始化作者（对应任务2-26、2-27要求）
    public Novel(int id, string title, string author) 
        : base(id, title, ItemType.Novels)  // 调用基类构造函数，指定物品类型为小说
    {
        _author = author;
    }

    // 实现基类抽象方法：返回小说详情（包含标题和作者，对应任务2-30、2-31要求）
    public override string GetDetails()
    {
        return $"小说 - 编号：{Id}，标题：{Title}，作者：{Author}";
    }
}