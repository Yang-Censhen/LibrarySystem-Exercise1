namespace LibrarySystem;

// 图书馆物品基类，作为所有具体物品类的模板
public abstract class LibraryItem
{
    // 私有只读成员：编号、标题、物品类型（仅初始化时赋值，外部不可修改）
    private readonly int _id;
    private readonly string _title;
    private readonly ItemType _itemType;

    // 公共属性：提供对私有成员的只读访问
    public int Id => _id;
    public string Title => _title;
    public ItemType ItemType => _itemType;

    // 构造函数：初始化所有只读成员（对应任务1-18要求）
    public LibraryItem(int id, string title, ItemType itemType)
    {
        _id = id;
        _title = title;
        _itemType = itemType;
    }

    // 抽象方法：由子类实现物品详情展示（对应任务1-19、1-20要求）
    public abstract string GetDetails();
}