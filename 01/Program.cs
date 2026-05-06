namespace _01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> _inputList;
            _inputList = new List<string>();
            Console.WriteLine("輸入數字(用到逗號分開)：");
            _inputList = Console.ReadLine().Split(',').ToList();
            _inputList.Reverse();
            var outputList = _inputList;
            string result = string.Join(",", outputList);
            Console.Write(result);
        }
        //static List<Input> CreatInput()
        //{
        //    return new List<Input>()
        //    {
                
        //    }

        //}
    }
    //internal class Input
    //{
    //    public int Number { get; set; }
    //}
}
