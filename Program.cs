namespace LeetCode_2651
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter ArrivalTime:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter DelayedTime:");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("The Time:");
            Console.WriteLine(FindDelayedArrivalTime(a, b));

          
            int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
            {
              


                int time;
                time = (arrivalTime + delayedTime) % 24;

                
                int result;
                result = time;
                return result;
            }
        }
    }
}