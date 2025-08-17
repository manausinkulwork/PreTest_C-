namespace Exam01;

internal class Program
{
    static void Main(string[] args)
    {
        IEnumerable<int> numbers = NumberGenerator.Create().Random();
        // TODO: Your solution goes here.
        Console.WriteLine("Random Value:");
        int[] arr = numbers.ToArray();
        for (int i = 0; i < arr.Length; i++) {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine(); 
        for (int i = 0; i < arr.Length - 1; i++) {
            for (int j = 0; j < arr.Length - i - 1; j++) {
                if (arr[j] > arr[j + 1]) {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        Console.WriteLine("Sort by:");
        for (int i = 0; i < arr.Length; i++) {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        double specialNumber;
            int n = arr.Length;
            if (n % 2 != 0) {
                // Console.WriteLine(n / 2);
                specialNumber = arr[n / 2];
            } else {
                int mid1 = arr[(n / 2) - 1];
                int mid2 = arr[n / 2];
                specialNumber = (mid1 + mid2) / 2.0;
            }
            Console.WriteLine("Special Number: " + specialNumber);
    }
}
