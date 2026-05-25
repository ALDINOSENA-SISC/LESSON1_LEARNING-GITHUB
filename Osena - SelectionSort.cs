using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numberArray = { 14, 7, 23, 3, 41, 18, 9, 35, 5, 27, 11, 46, 2, 38, 19, 8, 30, 16, 43, 22 };

            Console.WriteLine("Original Array: ");
            for (int i = 0; i < numberArray.Length; i++)
            {
                Console.Write(numberArray[i] + " ");
            }

            BubbleSort(numberArray);
            Console.WriteLine("\n\nSorted Array (Bubble Sort): ");
            for (int i = 0; i < numberArray.Length; i++)
            {
                Console.Write(numberArray[i] + " ");
            }

            /*SelectionSort(numberArray);
            Console.WriteLine("\n\nSorted Array (Selection Sort): ");
            for (int i = 0; i < numberArray.Length; i++)
            {
                Console.Write(numberArray[i] + " ");
            }*/

            Console.ReadKey();
            
        }

        static int[] BubbleSort(int[] numberArray)
        {
            for (int i = 0; i < numberArray.Length-1; i++) 
            {
                for (int j = 0; j < numberArray.Length-1-i; j++)
                {
                    if (numberArray[j] > numberArray[j+1])
                    {
                        int temp = numberArray[j];
                        numberArray[j] = numberArray[j+1];
                        numberArray[j + 1] = temp;
                    }
                }
            }

            return numberArray;
        }

        static int[] SelectionSort(int[] numberArray)
        {
            
            for (int i = 0; i < numberArray.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < numberArray.Length; j++)
                {
                    if (numberArray[min] > numberArray[j]) 
                    {
                        min = j;
                    }
                }

                int temp = numberArray[i];
                numberArray[i] = numberArray[min];
                numberArray[min] = temp;  
            }

            return numberArray;
        }
    }
}
