namespace Homework2;

class Question3
{
    class Statistics
    {
        internal void AnalyzeNumbers(int firstNumber, ref int secondNumber, out int thirdNumber)
        {
            thirdNumber = firstNumber + secondNumber;
            secondNumber = Convert.ToInt32(Math.Pow(secondNumber, 2));
            WriteLine($"Your first parameter is {firstNumber}");
        }
    }

    public static void Q3()
    {
        Write("Please enter first number: ");
        int firstNumber = Convert.ToInt32(ReadLine());

        Write("Please enter second number: ");
        int secondNumber = Convert.ToInt32(ReadLine());

        //* Give default value to third number (for int will be 0)
        int thirdNumber = default;
        Write($"The value of third number before change is {thirdNumber}\n\n");

        Statistics statics = new();
        statics.AnalyzeNumbers(firstNumber, ref secondNumber, out thirdNumber);

        WriteLine($"Second number is {secondNumber} and third number is {thirdNumber}");
    }
}
