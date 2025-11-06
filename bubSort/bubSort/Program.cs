namespace bubSort
{
    internal class Program
    {
        static void ligma(int[] given)
        {
            Console.WriteLine("Before sorting:");
            foreach (int thing in given)
            {
                Console.WriteLine(thing); //unordered list
            }

            BubbleSort(given); //sort in numerical order

            Console.WriteLine("After sorting:");
            foreach (int thing in given)
            {
                Console.WriteLine(thing); //ordered list
            }

        }

        static void sigma(int[] given) //same but with default sort
        {
            Console.WriteLine("Before sorting:");
            foreach (int thing in given)
            {
                Console.WriteLine(thing);
            }

            Array.Sort(given);
            Console.WriteLine("After sorting:");
            foreach (int thing in given)
            {
                Console.WriteLine(thing);
            }

        }


        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++) // Outer loop — passes through array
            {
                for (int j = 0; j < n - i - 1; j++) // Inner loop — compares neighbors
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // swap arr[j] and arr[j + 1]
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            int[] ligmarray = [-11, 12, -42, 0, 1, 90, 68, 6, -9];
            int[] sigmarray = [-11, 12, -42, 0, 1, 90, 68, 6, -9];
            Console.WriteLine("ligmarray:");
            ligma(ligmarray);
            Console.WriteLine("sigmarray:");
            sigma(sigmarray);
        }


    }
}