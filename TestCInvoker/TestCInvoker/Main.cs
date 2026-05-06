using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace TestCInvoker
{
    internal class Main
    {

        public static void RunA()
        {

            int test = AdaInterface.GetCurrentThreadId();

            Console.WriteLine($"DLL Test, thread ID is {test}");


            int enteredNumber = 2;
            int doubled = AdaInterface.my_func(enteredNumber);
            //int doubled = enteredNumber;

            Console.WriteLine($"{enteredNumber} doubled is {doubled}, tada!");


            Console.ReadLine();

        }

        public static void Run()
        {

            Console.Write("Check it out, i can double a number using ada code, Enter Numebr: ");

            bool validNumEntered = false;

            int enteredNumber = 0;

            while (!validNumEntered)
            {
                if (int.TryParse(Console.ReadLine(), out enteredNumber))
                {
                    validNumEntered = true;
                }
                else
                {
                    Console.Write("Enter Valid Number: ");
                }
            }


            int doubled = AdaInterface.my_func(enteredNumber);
            //int doubled = enteredNumber;

            Console.WriteLine($"{enteredNumber} doubled is {doubled}, tada!");
            Console.WriteLine($"I can even triple it! {enteredNumber} trippled is {AdaInterface.Trippler(enteredNumber)}");


            Console.ReadLine();

        }
    }


    public class AdaInterface
    {

        [DllImport("libmath.dll")]
        public static extern int my_func(int a);
        [DllImport("libmath.dll")]
        public static extern int Trippler(int a);


        [DllImport("kernel32.dll")]
        public static extern int GetCurrentThreadId();
    }
}
