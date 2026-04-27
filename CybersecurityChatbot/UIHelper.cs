// This line tells the compiler that I want to use some ready‑made tools from the "System" namespace.
// Namespaces are like folders that organize code. "System" contains basic things like Console.
using System;

// This line brings in tools that help me pause the program (sleep) and work with characters.
// "System.Threading" has things like Thread.Sleep, which I use to create a typing effect.
using System.Threading;

// I am creating a class called "UIHelper". A class is like a blueprint or a container for related code.
// I mark it as "public" so that other parts of my program (like the Chatbot class) can use it.
// I mark it as "static" because I don't need to create an object (an instance) of this class to use its methods.
// This class just groups together helpful tools for making the console look nice.
public static class UIHelper
{
    // This method changes the colour of the text that will be printed next.
    // "public" means other classes can call it. "static" means I call it on the class name, not on an object.
    // "void" means this method doesn't return any value; it just does something.
    // "ConsoleColor color" is a parameter: when I call this method, I have to give it a colour (like ConsoleColor.Red).
    public static void SetColor(ConsoleColor color)
    {
        // "Console" is a built‑in class that controls the black command window.
        // "ForegroundColor" is a property that decides the colour of the text.
        // The dot (.) is used to say "go inside Console and get ForegroundColor".
        // I set it to the colour I passed in.
        Console.ForegroundColor = color;
    }

    // This method resets the text colour back to the default (usually white).
    public static void ResetColor()
    {
        // "Console.ResetColor()" is a built‑in method that restores the original colours.
        Console.ResetColor();
    }

    // This method makes text appear as if it's being typed, one character at a time.
    // It takes two parameters: the text to type, and a delay in milliseconds (default is 50).
    public static void TypeWrite(string text, int delay = 50)
    {
        // "foreach" is a loop that goes through each item in a collection.
        // "char c" means I create a variable "c" that will hold one character at a time.
        // "in text" means I'm looping through all the characters inside the string "text".
        foreach (char c in text)
        {
            // "Console.Write(c)" prints the current character without moving to a new line.
            // The dot means "use the Write method from the Console class".
            Console.Write(c);
            // "Thread.Sleep(delay)" pauses the program for 'delay' milliseconds.
            // This creates the typing effect. I use the "delay" that was passed in (or 50 if not given).
            Thread.Sleep(delay);
        }
        // After the loop finishes, I print a new line (like pressing Enter) to move to the next line.
        Console.WriteLine();
    }

    // This method prints a nice header with a title centered inside a border of equals signs.
    public static void PrintHeader(string title)
    {
        // First, I change the text colour to cyan (a light blue) to make the header stand out.
        // I call the SetColor method I defined above, giving it the colour I want.
        SetColor(ConsoleColor.Cyan);
        // I decide the width of the header – how many characters wide the border will be.
        int width = 70;

        // "new string('=', width)" creates a new string made of '=' repeated 'width' times.
        // For example, if width is 70, it creates a line of 70 equal signs.
        // "Console.WriteLine()" prints that line and moves to the next line.
        Console.WriteLine(new string('=', width));

        // I want to print the title so it's centered.
        // $"{title.PadLeft(...)}" is called string interpolation – it lets me put code inside {}.
        // "title.PadLeft((width + title.Length) / 2)" calculates how many spaces to add on the left
        // so that the title appears in the middle of the 70‑character line.
        Console.WriteLine($"{title.PadLeft((width + title.Length) / 2)}");

        // I print another line of equals signs to close the header.
        Console.WriteLine(new string('=', width));

        // Finally, I reset the colour back to normal so that the rest of the text uses the default.
        ResetColor();
    }

    // This method prints a simple separator line of dashes.
    public static void PrintSeparator()
    {
        // I set the colour to dark gray so it's subtle.
        SetColor(ConsoleColor.DarkGray);
        // I print 70 dashes.
        Console.WriteLine(new string('-', 70));
        // I reset the colour back.
        ResetColor();
    }
}