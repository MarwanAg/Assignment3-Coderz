//Assignment 3 - Function
using Assignment3.Classes;

Console.WriteLine("Enter your Input");

WordsCounter counterW = new WordsCounter();
counterW.Input = Console.ReadLine();

Console.WriteLine(counterW.Process());