namespace _2651
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
                //1.函式 2.回傳值int{} 3.輸入參數 arrivalTime delayedTime
               int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
               {


            //1.輸入
            //int arrivalTime; //火車到達的時間
            //int delayedTime; //延誤的小時數


            //2.處理
            int touNumbers;
            touNumbers = (arrivalTime + delayedTime) % 24;

            //輸出
            int result;
            result = touNumbers;
            return result;
               }  
        }
    }    
}
