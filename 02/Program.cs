namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("輸入數字："); 
            int input = int.Parse(Console.ReadLine());
            var output = Enumerable.Range(0, input)//Range代表產生Input長度相同的序列
                .Select(x => string.Join("", Enumerable.Repeat(input - x, x + 1)));
            Console.WriteLine(string.Join(Environment.NewLine, output));
        }
    }
}
