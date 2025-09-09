namespace LibrarySystem;

// 会员类，代表图书馆系统的用户
public class Member
{
    // 私有只读成员：会员姓名（仅初始化时赋值，对应任务5-43、5-44要求）
    private readonly string _name;

    // 私有列表：存储会员已借阅的物品（对应任务5-45、5-46要求）
    private readonly List<LibraryItem> _borrowedItems = new List<LibraryItem>();

    // 公共属性：提供对会员姓名的只读访问
    public string Name => _name;

    // 构造函数：仅接收姓名参数（对应任务5-47要求）
    public Member(string name)
    {
        _name = name;
    }

    // 借阅物品方法（对应任务5-48、5-49、5-50要求）
    public string BorrowItem(LibraryItem item)
    {
        // 检查是否已借阅3件物品，超过则返回限制提示
        if (_borrowedItems.Count >= 3)
        {
            return "您最多只能借阅3件物品。";
        }

        // 未超过限制，添加物品到借阅列表并返回成功提示
        _borrowedItems.Add(item);
        return $"{item.Title} 已成功添加到 {_name} 的借阅列表中。";
    }

    // 归还物品方法（修正原文"RetrunItems"拼写错误，对应任务5-51、5-52、5-53要求）
    public string ReturnItem(LibraryItem item)
    {
        // 检查物品是否在借阅列表中
        if (_borrowedItems.Contains(item))
        {
            // 存在则移除并返回成功提示
            _borrowedItems.Remove(item);
            return $"{item.Title} 已成功归还。";
        }

        // 不存在则返回提示
        return $"{item.Title} 不在 {_name} 的借阅列表中。";
    }

    // 获取已借物品列表方法（返回列表副本，避免外部修改，对应任务5-54、5-55要求）
    public List<LibraryItem> GetBorrowedItems()
    {
        return new List<LibraryItem>(_borrowedItems);
    }
}