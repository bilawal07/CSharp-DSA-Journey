using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Xml.Linq;

namespace CSharpDsaPractice._04_Classes_Objects
{
    //Easy - make a Book class with Title and Price, a Show() method, and create two books.

    //public class Book
    //{
    //    private string Title;
    //    private int Price;

    //    public Book(string title, int price)
    //    {
    //        if (!string.IsNullOrWhiteSpace(title)) Title = title;
    //        else Title = "Unknown Title";

    //        if (price > 0) Price = price;
    //    }
    //    public void Show()
    //    {
    //        Console.WriteLine($"Title of Book is: '{Title}' and it's Price is: '{Price}'");
    //    }
    //}



    // Medium - Make a BankAccount class with a private balance, Deposit and Withdraw methods (Withdraw must refuse if the amount is more than the balance), and a GetBalance() method.

    //public class BankAccount
    //{
    //    private double balance;

    //    public void Deposit(double requestedAmount)
    //    {
    //        if(requestedAmount > 0) 
    //            balance += requestedAmount;
    //        else
    //            Console.WriteLine("Deposit amount must be positive.");
    //    }

    //    public void Withdraw(double requestedAmount)
    //    {
    //        if (requestedAmount > 0 && requestedAmount <= balance)
    //        {
    //            balance -= requestedAmount;
    //        }
    //        else
    //        {
    //            Console.WriteLine("Withdrawal refused: Insufficient funds or invalid amount.");
    //        }
    //    }

    //    public double GetBalance()
    //    {
    //        return balance;
    //    }
    //}



    //Hard - Make a Node class and link three nodes 10, 20, 30 using Next. Then walk from the first node with a while loop and print every value. (Hint: current = current.Next)

    public class Node
    {
        public int Value;
        public Node Next;
        public Node(int value)
        {
            Value = value;
            Next = null;
        }
    }

    public class Day04_Classes_objects
    {
        public static void Run()
        {
            //Easy - make a Book class with Title and Price, a Show() method, and create two books.

            //    Book book1 = new Book("C#", 2700);
            //    book1.Show();

            //    Book book2 = new Book("DSA", 3300);
            //    book2.Show();



            // Medium - Make a BankAccount class with a private balance, Deposit and Withdraw methods (Withdraw must refuse if the amount is more than the balance), and a GetBalance() method.

            //BankAccount bankAccount = new BankAccount();
            //Console.WriteLine($"Your Current Balance is: {bankAccount.GetBalance()}");
            //bankAccount.Deposit(100);
            //bankAccount.Withdraw(80);
            //Console.WriteLine($"Your Current Balance is: {bankAccount.GetBalance()}");



            //Hard - Make a Node class and link three nodes 10, 20, 30 using Next. Then walk from the first node with a while loop and print every value. (Hint: current = current.Next)
            Node node1 = new Node(10);
            Node node2 = new Node(20);
            Node node3 = new Node(30);

            node1.Next = node2;
            node2.Next = node3;

            Node current = node1;
            while (current != null)
            {
                Console.WriteLine($"{current.Value}");
                current = current.Next;
            }
        }
    }
}
