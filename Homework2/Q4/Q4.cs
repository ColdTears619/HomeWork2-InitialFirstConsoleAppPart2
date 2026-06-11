namespace Homework2;

class Question4
{
    class ArrayAnalyzer
    {
        internal void AnalyzeArray(ref int max, out double average, int[] array)
        {
            int sum = 0;
            for (int index = 0; index < array.Length; index++)
            {
                sum += array[index];
                if (array[index] > max) max = array[index];
            }

            average = (double)sum / array.Length;
        }
    }

    public static void Q4()
    {
        //* Set array size by user
        Write("Please enter size of array: ");
        int arraySize = Convert.ToInt32(ReadLine());
        int[]? array = new int[arraySize];

        //* Give value to every index in array
        for (int index = 0; index < arraySize; index++)
        {
            Write($"Enter for {index + 1}th slot: ");
            array[index] = Convert.ToInt32(ReadLine());
        }

        int maxNumberInArray = 0;
        double average;

        //* Calculate average and get maximum value in array
        ArrayAnalyzer arrayAnalyzer = new();
        arrayAnalyzer.AnalyzeArray(ref maxNumberInArray, out average, array);

        WriteLine($"\nThe max number in array is {maxNumberInArray} and average of array is {average}");
    }
}
