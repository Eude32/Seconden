namespace Seconden
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Geef het aantal seconden in: ");
            string? input = Console.ReadLine();
            int.TryParse(input, out int totaalSeconden); // converts input (string) directly to integer

            //Dividing by 3600 gives the number of full hours. This uses integer division, so it ignores leftover seconds, so 2,2 = 2
            int uren = totaalSeconden / 3600; 
      
            //This gives the seconds left after removing the full hours. modulus means the reminder after dividind the numbers
            int resterendeSeconden = totaalSeconden % 3600;
            
            //Divide the remaining seconds by 60 to get full minutes.
            int minuten = resterendeSeconden / 60;

            // % 60 gives the leftover seconds after removing full minutes.
            int seconden = resterendeSeconden % 60;


            Console.WriteLine($"H: {uren} M: {minuten} S: {seconden}");

            /* 
                3665 seconds = 1 hour (3600 seconds)
                65 seconds left
                1 minute (60 seconds)
                5 seconds left 
            */
        }
    }
}
