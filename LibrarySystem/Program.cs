namespace LibrarySystem;

// 主程序类，程序入口点
class Program
{
    static void Main(string[] args)
    {
        // 1. 创建图书馆管理器实例（对应任务7-82要求）
        LibraryManager library = new LibraryManager();

        // 2. 向馆藏添加物品（小说、杂志、教科书，对应任务7-83要求）
        library.AddItem(new Novel(1, "《活着》", "余华"));          // 小说（编号1）
        library.AddItem(new Magazine(2, "《国家地理》", 202509)); // 杂志（编号2，2025年9月刊）
        library.AddItem(new TextBook(3, "《C# 入门到精通》", "清华大学出版社")); // 教科书（编号3）
        library.AddItem(new Novel(4, "《百年孤独》", "加西亚·马尔克斯")); // 新增小说（编号4，用于测试借阅限制）

        // 3. 创建会员实例（Alice和Bob，对应任务7-84、7-85要求）
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        // 4. 注册会员到图书馆（对应任务7-86要求）
        library.RegisterMember(alice);
        library.RegisterMember(bob);
        Console.WriteLine("已成功注册会员：Alice、Bob");
        Console.WriteLine(); // 空行用于分隔输出，提升可读性

        // 5. 显示馆藏目录（对应任务7-88要求）
        library.ShowCatalog();
        Console.WriteLine();

        // 6. Alice借阅编号1、2、3的物品（修正原文"FindItemByIt"拼写错误，对应任务7-89、7-90、7-91要求）
        LibraryItem? item1 = library.FindItemById(1); // 查找编号1的小说
        LibraryItem? item2 = library.FindItemById(2); // 查找编号2的杂志
        LibraryItem? item3 = library.FindItemById(3); // 查找编号3的教科书
        
        // 若找到物品则执行借阅
        if (item1 != null) Console.WriteLine(alice.BorrowItem(item1));
        if (item2 != null) Console.WriteLine(alice.BorrowItem(item2));
        if (item3 != null) Console.WriteLine(alice.BorrowItem(item3));
        Console.WriteLine();

        // 7. Alice尝试借阅编号4的物品（测试借阅限制，对应任务7-92、7-93、7-94要求）
        LibraryItem? newNovel = library.FindItemById(4);
        if (newNovel != null) Console.WriteLine(alice.BorrowItem(newNovel));
        Console.WriteLine();

        // 8. 验证Alice的已借物品（辅助测试，确认借阅结果）
        Console.WriteLine($"=== {alice.Name} 的已借物品列表 ===");
        foreach (var borrowedItem in alice.GetBorrowedItems())
        {
            Console.WriteLine(borrowedItem.GetDetails());
        }
        Console.WriteLine("======================");
    }
}