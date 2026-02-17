// See https://aka.ms/new-console-template for more information
class QueueTester
{
    public QueueTester()
    {
        Queue<int> numbers = new Queue<int>();
        // fill the queue 
        Console.WriteLine("Populating the queue:");
        foreach (int number in new int[4] { 9, 3, 7, 2 })
        {
            numbers.Enqueue(number);
            Console.WriteLine("{0} has joined the queue", number);
        }
        // iterate through the queue 
        Console.WriteLine("\nThe queue contains the following items:");
        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
        //Checke hvad ligger forrest
        int i = numbers.Peek();
        Console.WriteLine($"In front {i}");

        // empty the queue 
        Console.WriteLine("\nDraining the queue:");
        while (numbers.Count > 0)
        {
            int number = numbers.Dequeue();
            Console.WriteLine("{0} has left the queue", number);
        }
        
    }
}