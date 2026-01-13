using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_task2_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            BankAccount acc1 = new BankAccount("1001","Sarah",500,"Saving","Ramth Branch");

            acc1.Deposit(200);
            acc1.Withdraw(100);
            acc1.DisplayInfo();

            Console.WriteLine("\n");

            
            BankAccount acc2 = new BankAccount("1002", "Yaqeen", 300, "Current", "Irbid Branch");

            acc2.Withdraw(500);   
            acc2.Deposit(-50);    
            acc2.DisplayInfo();
        }
    }
}
