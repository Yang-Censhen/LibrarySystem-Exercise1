namespace LibrarySystem;

// 教科书类，继承自图书馆物品基类
public class TextBook : LibraryItem
{
    // 私有只读成员：出版商（字符串类型，仅初始化时赋值，对应任务4-39要求）
    private readonly string _publisher;

    // 公共属性：提供对出版商的只读访问
    public string Publisher => _publisher;

    // 构造函数：继承基类构造函数，同时初始化出版商（对应任务4-40要求）
    public TextBook(int id, string title, string publisher)
        : base(id, title, ItemType.TextBook)  // 调用基类构造函数，指定物品类型为教科书
    {
        _publisher = publisher;
    }

    // 实现基类抽象方法：返回教科书详情（包含标题和出版商）
    public override string GetDetails()
    {
        return $"教科书 - 编号：{Id}，标题：{Title}，出版商：{Publisher}";
    }
}