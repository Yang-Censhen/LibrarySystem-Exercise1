namespace LibrarySystem;

// 图书馆管理器类，负责管理馆藏、会员和查询功能
public class LibraryManager
{
    // 私有列表：存储图书馆所有馆藏物品（对应任务6-59、6-60要求）
    private readonly List<LibraryItem> _catalog = new List<LibraryItem>();

    // 私有列表：存储图书馆所有注册会员（对应任务6-61、6-62要求）
    private readonly List<Member> _members = new List<Member>();

    // 添加馆藏物品方法（无返回值，仅添加物品到目录，对应任务6-63、6-64、6-65要求）
    public void AddItem(LibraryItem item)
    {
        _catalog.Add(item);
    }

    // 注册会员方法（无返回值，仅添加会员到列表，对应任务6-66、6-67、6-68要求）
    public void RegisterMember(Member member)
    {
        _members.Add(member);
    }

    // 显示馆藏目录方法（遍历目录并展示所有物品详情，对应任务6-69、6-70要求）
    public void ShowCatalog()
    {
        Console.WriteLine("=== 图书馆馆藏目录 ===");
        if (_catalog.Count == 0)
        {
            Console.WriteLine("当前暂无馆藏物品。");
            return;
        }

        foreach (var item in _catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
        Console.WriteLine("======================");
    }

    // 按编号查找物品方法（lambda表达式实现，可能返回null，对应任务6-71、6-72要求）
    public LibraryItem? FindItemById(int id) => _catalog.Find(i => i.Id == id);

    // 按姓名查找会员方法（逻辑同物品查询，对应任务6-77、6-78、6-79要求）
    public Member? FindMemberByName(string name) => _members.Find(m => m.Name == name);
}