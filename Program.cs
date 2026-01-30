using System;
using ClassLibrary3;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Starting AI Library Test ---");

        MyAILibrary aiLib = new MyAILibrary();

        // Test 1: Text Generation
        Console.WriteLine("\n[Test] Text Generation:");
        string result = aiLib.GenerateText(
            "Write a one-sentence story about a sentient robot."
        );

        Console.WriteLine("Result:");
        Console.WriteLine(result);

        // Test 2: Assistant Agent
        Console.WriteLine("\n[Test] Agent:");
        string agentReply = aiLib.RunAgent(
            "You are a helpful travel guide.",
            "Suggest one place to visit in New Jersey."
        );

        Console.WriteLine(agentReply);

        Console.WriteLine("\n--- Tests Completed ---");
        Console.ReadLine();
    }
}
