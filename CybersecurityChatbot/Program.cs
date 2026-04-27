// This line brings in the basic tools I need, like Console and other fundamental things.
// The "using System;" statement means I can use things like "Console" without writing "System.Console" every time.
using System;

// I'm inside a namespace called CybersecurityChatbot. A namespace is like a folder that groups related code.
// It helps keep things organised and prevents naming conflicts with other code.
namespace CybersecurityChatbot
{
    // I'm creating a class called Program. A class is a container that holds code and data.
    // In C#, every program must have at least one class with a method named Main.
    class Program
    {
        // This is the Main method. It's the entry point – when I run the program, this is where execution starts.
        // "static" means I don't need to create an object of the Program class to call it. The system can just call it directly.
        // "void" means this method doesn't return any value.
        // "string[] args" is an array of strings that can hold command‑line arguments (if I start the program with extra text).
        static void Main(string[] args)
        {
            // I set the title of the console window. This is what appears at the top of the window.
            // "Console.Title" is a property that controls the window title.
            // I assign a string that includes the name of the bot and its purpose.
            Console.Title = "CipherGuard Lupus – Cipher Guard (Cybersecurity Bot)";

            // "#if WINDOWS" is a preprocessor directive. It means the code between this and "#endif" will only be compiled
            // if the target platform is Windows. This is because the next three lines use features that are only available on Windows.
            // The "#if" checks if a symbol called WINDOWS is defined. It's defined automatically when I target Windows in my project.
#if WINDOWS

            // I set the width of the console window in characters.
            // "Console.WindowWidth" controls how many characters can fit horizontally.
            // I choose 150 because my ASCII art is wide and I want to see it without wrapping.
            Console.WindowWidth = 150;

            // "Console.BufferWidth" controls the width of the scrollable area. If the window is smaller,
            // I can still scroll horizontally to see the whole line. I set it to 150 as well.
            Console.BufferWidth = 150;

            // I set the height of the console window in lines. This makes the window taller so more text fits.
            Console.WindowHeight = 50;

#endif // This marks the end of the Windows‑only block.

            // I create a new object (instance) of the Chatbot class.
            // "new Chatbot()" calls the constructor (a special method that creates a new Chatbot).
            // I store that new object in a variable named "bot". The type of the variable is Chatbot.
            Chatbot bot = new Chatbot();

            // Now I call methods on the bot object. Each dot means "go inside the bot object and use that method".
            // First, I play the voice greeting. This method plays the WAV file.
            bot.PlayGreeting();

            // Then I display the ASCII art from the text file.
            bot.DisplayAsciiArt();

            // I greet the user, ask for their name, and personalise the conversation.
            bot.GreetUser();

            // Finally, I start the main conversation loop. This method will keep running until the user types "exit" or "quit".
            bot.StartConversation();
        }
    }
}