namespace HW_9
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    class Program
    {
        static async Task Main()
        {
            int[] num = { 5, 10, 3, 8, 15, 2 };
            Task<int> minTask = Task.Run(() => num.Min());
            Task<int> maxTask = Task.Run(() => num.Max());
            Task<double> avgTask = Task.Run(() => num.Average());
            Task<int> sumTask = Task.Run(() => num.Sum());
            await Task.WhenAll(minTask, maxTask, avgTask, sumTask);
            Console.WriteLine($"min: {minTask.Result}");
            Console.WriteLine($"max: {maxTask.Result}");
            Console.WriteLine($"average: {avgTask.Result}");
            Console.WriteLine($"sum: {sumTask.Result}");
        }
    }
}
