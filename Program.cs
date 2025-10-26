namespace _2651
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Eeter ArrivalTime");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Eeter DelayedTime");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("The Time");
            Console.WriteLine(FindDelayedArrivalTime(a, b));

            //LeetCode 2651. Calculate Delayed Arrival Time
            int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
            {
                //1.輸入
                //int arrivalTime
                //int delayedTime

                //2.處理
                int slme;
                slme = (arrivalTime + delayedTime) % 24;

                //3.輸出
                int result;
                result = slme;
                return result;
            }
        }
    }
}
