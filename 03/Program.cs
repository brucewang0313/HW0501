namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入數字(用到逗號分開)：");
            var input = Console.ReadLine().Split(',').ToList();
            var numbers = input.GroupBy((x) => int.Parse(x) % 2 == 0);
            List<string> evenList = numbers.FirstOrDefault((x) => x.Key == true)?.ToList() ?? new List<string>();
            List<string> oddList = numbers.FirstOrDefault((x) => x.Key == false)?.ToList() ?? new List<string>();
            Console.WriteLine($"偶數：{string.Join(",", evenList)}");
            Console.WriteLine($"奇數：{string.Join(",", oddList)}");
        }
    }
}
