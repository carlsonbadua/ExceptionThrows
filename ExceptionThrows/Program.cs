// Prompt the user for the lower and upper bounds
Console.Write("Enter the lower bound: ");
int lowerBound = int.TryParse(Console.ReadLine(), out int lb) ? lb : 0;

Console.Write("Enter the upper bound: ");
int upperBound = int.TryParse(Console.ReadLine(), out int ub) ? ub : 0;

decimal averageValue = 0;

bool exit = false;
do
{

    try
    {
        // Calculate the sum of the even numbers between the bounds
        averageValue = AverageOfEvenNumbers(lowerBound, upperBound);

        // Display the value returned by AverageOfEvenNumbers in the console
        Console.WriteLine($"The average of even numbers between {lowerBound} and {upperBound} is {averageValue}.");
        exit = true;
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine("////////////////////");
        Console.WriteLine("An error has occured");
        Console.WriteLine(ex.Message);
        Console.WriteLine($"The upper bound ({upperBound}) is less than or equal to ({lowerBound}).");
        Console.WriteLine("Enter a new upper bound: ");
        string? userResponse = Console.ReadLine();
#pragma warning disable CS8602 // Dereference of a possibly null reference.
        if (userResponse.ToLower().Contains("exit"))
        {
            exit = true;
        }
        else
        {
            exit = false;
            upperBound = int.TryParse(userResponse, out int uB) ? uB : 0;
        }
#pragma warning restore CS8602 // Dereference of a possibly null reference.
    }
}
while (exit == false);

// Wait for user input
Console.ReadLine();

static decimal AverageOfEvenNumbers(int lowerBound, int upperBound)
{
    if (lowerBound >= upperBound)
    {
        ArgumentOutOfRangeException argumentOutOfRangeException = new ArgumentOutOfRangeException(nameof(upperBound), "ArgumentOutOfRangeException: Upper bound is less than or equal to lower bound.");
        throw argumentOutOfRangeException;
    }


    int sum = 0;
    int count = 0;
    decimal average = 0;

    for (int i = lowerBound; i <= upperBound; i++)
    {
        if (i % 2 == 0)
        {
            sum += i;
            count++;
        }
    }

    average = (decimal)sum / count;

    return average;
}
