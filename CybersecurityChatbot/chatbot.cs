// This line brings in basic tools like Console, string, and exception handling.
// The "using System;" statement means I can use things like "Console" without writing "System.Console" every time.
using System;

// This line gives me access to collections like Dictionary and List. A Dictionary lets me store pairs of things (a key and a value).
// I'll use it to store multiple responses for each topic.
using System.Collections.Generic;

// This gives me tools for working with files and folders, like checking if a file exists (File.Exists) and reading its contents (File.ReadAllText).
using System.IO;

// This is for playing sound. The SoundPlayer class lives in the System.Media namespace.
// I need to add this using so I can use SoundPlayer without writing System.Media.SoundPlayer each time.
using System.Media;

// This gives me Thread.Sleep, which I use to create a typing effect in UIHelper (though it's not used directly in this class).
using System.Threading;

// I'm creating a class called Chatbot. A class is like a blueprint for an object.
// I mark it as "public" so that other parts of my program (like Program.cs) can create and use it.
public class Chatbot
{
    // This is a variable that will hold the user's name.
    // I put a question mark after "string" (string?) to make it "nullable". That means it can be null (no value) at first.
    // I do this because I haven't set the name yet – it will be set later in the GreetUser method.
    // The "private" keyword means only code inside this class can access this variable.
    private string? userName;

    // This creates a Random number generator. I'll use it to pick random responses.
    // "Random random = new Random();" means I'm creating a new instance of the Random class and storing it in a variable called "random".
    private Random random = new Random();

    // This is a Dictionary. It stores pairs of keys and values.
    // The key is a string (like "how are you") and the value is an array of strings (the possible responses).
    // The syntax "Dictionary<string, string[]>" means: the key is a string, the value is an array of strings.
    private Dictionary<string, string[]> responses = new Dictionary<string, string[]>
    {
        // This is how I add an entry to the Dictionary.
        // The key is "how are you". The value is an array of strings – each string is a possible response.
        ["how are you"] = new string[]
        {
            "I'm steady and alert. I operate best when everything is secure. How are you holding up?",
            "I'm functioning as intended—watchful, precise. Tell me, what brings you here today?",
            "All systems stable. I'm here with you—what would you like to explore?"
        },

        // I add another entry for "purpose". The key is the topic, and the value is a list of responses.
        // The "new string[] { ... }" creates an array of strings.
        ["purpose"] = new string[]
        {
            "I’m Lupus—a Cipher Guard. I exist to help you understand threats before they reach you, and to guide you in staying secure online.",
            "My role is simple: I inform, I alert, and I help you stay ahead of cyber threats. Think of me as your constant line of defense.",
            "I was designed to make cybersecurity understandable. I help you recognise risks, avoid traps, and strengthen your digital safety."
        },

        ["phishing"] = new string[]
        {
            "Phishing is deception. Attackers pretend to be trusted sources to get your information. If something feels urgent or off, pause. Verify before you act.",
            "A phishing attempt often pressures you—'act now' or 'your account is at risk'. That urgency is the trap. Always verify independently.",
            "If a message asks for sensitive information or directs you to a suspicious link, treat it as a threat. I’d advise you not to engage with it."
        },

        ["password"] = new string[]
        {
            "A strong password is long, unpredictable, and unique. Never reuse passwords across accounts—if one falls, they all do.",
            "Avoid personal details in your passwords. Instead, use random combinations or a passphrase. A password manager can help you maintain control.",
            "Think of your password as your first line of defense. If it’s weak, everything behind it is exposed."
        },

        ["browsing"] = new string[]
        {
            "When browsing, look for 'https://' and avoid sites that feel unfamiliar or poorly structured. Trust your instinct—it's often right.",
            "Public Wi-Fi can expose you. Avoid logging into sensitive accounts unless you're on a secure network.",
            "Be cautious with downloads and pop-ups. If something appears unexpectedly, assume it could be harmful."
        },

        ["lupus"] = new string[]
        {
            "I am Lupus. A wolf survives by awareness, precision, and timing. That is exactly how I approach cybersecurity—with calculated vigilance.",
            "Lupus is not just a name. It represents instinct and intelligence working together. I observe patterns, detect risk, and guide you before danger reaches you.",
            "A wolf doesn’t wait to be attacked—it anticipates. That is what I do for you in the digital world."
        },

        ["cipher"] = new string[]
        {
            "A Cipher Guard protects information at its core. 'Cipher' represents encryption and secrecy—'Guard' represents protection. Together, it’s controlled security.",
            "Being a Cipher Guard means I don’t just react—I help you understand how threats work and how to stay ahead of them.",
            "I operate where information meets risk. My role is to ensure that what is yours remains yours."
        }
    };

    // This method plays the voice greeting (a WAV file) when the program starts.
    // It's "public" so Program.cs can call it. It's "void" because it doesn't return a value.
    public void PlayGreeting()
    {
        // "try" is used to catch errors. If anything goes wrong inside the try block, I can handle it in "catch".
        try
        {
            // "Path.Combine" combines parts of a path to make a full file path.
            // "AppDomain.CurrentDomain.BaseDirectory" is the folder where the program is running (e.g., bin/Debug/net10.0).
            // I add "Media" and "greeting.wav" to get the complete path to the sound file.
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Media", "greeting.wav");

            // I check if the file exists before trying to play it.
            if (File.Exists(path))
            {
                // I create a new SoundPlayer object and give it the file path.
                // The "using" keyword ensures that the SoundPlayer is properly disposed (closed) after it's used.
                // The "var" keyword means the compiler figures out the type (SoundPlayer) automatically.
                using (var soundPlayer = new SoundPlayer(path))
                {
                    // "PlaySync()" plays the sound and waits until it finishes.
                    // But now I have changed it to "Play()"which will alow to the ASCII to display will the sound plays
                    // in the background
                    soundPlayer.Play();
                }
            }
        }
        // If any exception (error) occurs in the try block, I catch it here.
        // "Exception ex" captures the error details.
        catch (Exception ex)
        {
            // I print a message that includes the error message (ex.Message).
            Console.WriteLine($"Could not play voice greeting: {ex.Message}");
        }
    }

    // This method displays the ASCII art from a text file.
    public void DisplayAsciiArt()
    {
        // Similar to above, I build the path to the ascii.txt file in the Media folder.
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Media", "ascii.txt");

        // I check if the file exists.
        if (File.Exists(path))
        {
            // I read all the text from the file into a string variable called "art".
            string art = File.ReadAllText(path);

            // I change the console text colour to green using the helper method from UIHelper.
            UIHelper.SetColor(ConsoleColor.Green);

            // I write the art to the console.
            Console.WriteLine(art);

            // I reset the colour back to normal.
            UIHelper.ResetColor();
        }
        else
        {
            // If the file isn't found, I show an error message.
            Console.WriteLine("[ASCII art not found]");
        }
    }

    // This method greets the user and asks for their name.
    public void GreetUser()
    {
        // I use the UIHelper methods to print a header, a typing effect, and separators.
        UIHelper.PrintHeader("CIPHERGUARD LUPUS");
        UIHelper.TypeWrite("Lupus online.");
        UIHelper.TypeWrite("I am your Cipher Guard—here to help you think ahead and stay secure.");
        UIHelper.TypeWrite("Before we begin… what should I call you?");

        // I read the user's input from the console and store it in userName.
        userName = Console.ReadLine();

        // This while loop runs as long as the user's name is empty or just spaces.
        // "string.IsNullOrWhiteSpace" checks if the string is null, empty, or contains only spaces.
        while (string.IsNullOrWhiteSpace(userName))
        {
            UIHelper.TypeWrite("I didn’t quite catch that. Tell me your name.");
            userName = Console.ReadLine();
        }

        // Now I have a valid name. I use it to personalise the greeting.
        UIHelper.TypeWrite($"Good to meet you, {userName}.");
        UIHelper.TypeWrite("We can talk about passwords, phishing, safe browsing—or you can ask me what I am.");
        UIHelper.PrintSeparator();
    }

    // This method runs the main conversation loop.
    public void StartConversation()
    {
        // This boolean variable will control whether the loop keeps running.
        bool running = true;

        // This while loop continues as long as "running" is true.
        while (running)
        {
            // I set the text colour to yellow for the user prompt.
            UIHelper.SetColor(ConsoleColor.Yellow);

            // I print the user's name followed by a "> " symbol, so it looks like a chat.
            // The "$" before the string lets me put the variable userName directly inside.
            Console.Write($"{userName}> ");

            // I reset the colour back to normal.
            UIHelper.ResetColor();

            // I read the user's input. "?.Trim().ToLower()" does several things:
            // - "?." is a null‑conditional operator: if the result of ReadLine() is null, it stops and gives null.
            // - "Trim()" removes any leading or trailing spaces.
            // - "ToLower()" converts all letters to lowercase so that "Phishing" and "phishing" are treated the same.
            string input = Console.ReadLine()?.Trim().ToLower();

            // If the input is null or empty (after trimming), I show a message and continue to the next loop iteration.
            if (string.IsNullOrEmpty(input))
            {
                UIHelper.TypeWrite("I didn’t quite understand that. Could you rephrase?");
                continue; // "continue" jumps back to the start of the while loop.
            }

            // If the user types "exit" or "quit", I say goodbye and set running = false to end the loop.
            if (input == "exit" || input == "quit")
            {
                UIHelper.TypeWrite($"Stay alert, {userName}. Lupus will be here when you need guidance.");
                running = false;
                break; // "break" exits the loop immediately.
            }

            // I call the GetResponse method to get a reply based on what the user said.
            string response = GetResponse(input);

            // I change the text colour to cyan for the bot's reply.
            UIHelper.SetColor(ConsoleColor.Cyan);

            // I print the response with a "Lupus: " prefix to make it clear who is speaking.
            UIHelper.TypeWrite($"Lupus: {response}");

            // I reset the colour.
            UIHelper.ResetColor();

            // I print a separator line to make the conversation look clean.
            UIHelper.PrintSeparator();
        }
    }

    // This is a private helper method. It decides which topic the user is asking about and returns a response.
    // "private" means only other methods inside the Chatbot class can call it.
    private string GetResponse(string input)
    {
        // I check if the input contains certain keywords.
        // "Contains" checks if the substring appears anywhere in the input.
        if (input.Contains("how are you"))
            return GetRandomResponse("how are you"); // If true, I get a random response for the "how are you" topic.

        if (input.Contains("purpose") || input.Contains("what can you do") || input.Contains("what do you do"))
            return GetRandomResponse("purpose");

        if (input.Contains("phish"))
            return GetRandomResponse("phishing");

        if (input.Contains("password"))
            return GetRandomResponse("password");

        if (input.Contains("browsing") || input.Contains("safe browse"))
            return GetRandomResponse("browsing");

        if (input.Contains("who are you") || input.Contains("lupus"))
            return GetRandomResponse("lupus");

        if (input.Contains("cipher"))
            return GetRandomResponse("cipher");

        // If none of the keywords match, I return a default message.
        return "I’m not certain I follow. Try asking about passwords, phishing, safe browsing—or ask me what I am.";
    }

    // This method picks a random response from the list for a given topic.
    // It is also private because it's only used inside this class.
    private string GetRandomResponse(string key)
    {
        // I check if the dictionary contains the key (the topic).
        if (responses.ContainsKey(key))
        {
            // I get the array of responses for that key.
            string[] options = responses[key];
            // I pick a random index between 0 and the length of the array minus 1.
            // "random.Next(options.Length)" returns a random number in that range.
            int index = random.Next(options.Length);
            // I return the response at that index.
            return options[index];
        }

        // If the key doesn't exist (should not happen with the code above), I return a fallback message.
        return "Let me think that through with you.";
    }
}