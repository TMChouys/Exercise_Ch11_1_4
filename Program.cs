namespace Exercise_Ch11_1_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 建立物件變數
            MyTime open = new MyTime(9, 30, 30);
            MyTime close = new MyTime(18, 30);
            // 呼叫物件的方法
            Console.WriteLine("開張時間: " + open.GetTime());
            Console.WriteLine("結束時間: " + close.GetTime());
            Console.Read();

        }
    }
}
