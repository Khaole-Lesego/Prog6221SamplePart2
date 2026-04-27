# Cybersecurity Awareness Chatbot – CipherGuard Lupus

Welcome! This is my **CipherGuard Lupus** cybersecurity awareness chatbot, built as Part 1 of my Programming 2 POE.  
It’s a console application that greets you with a voice, shows a cool ASCII logo, asks your name, and then chats with you about online safety – topics like passwords, phishing, safe browsing, and more.  

Below you’ll find everything you need to run it, plus a behind‑the‑scenes look at how I built it, the problems I ran into, and how I solved them.

---

## 📖 Table of Contents
- [How to Run](#how-to-run)
- [Project Overview](#project-overview)
- [My Development Journey](#my-development-journey)
  - [Errors I Encountered & How I Fixed Them](#errors-i-encountered--how-i-fixed-them)
  - [Multimedia Files](#multimedia-files)
  - [GitHub & CI Setup](#github--ci-setup)
- [Resources Used](#resources-used)
- [Harvard Reference List](#harvard-reference-list)

---

## 🚀 How to Run

1. **Clone the repository**  
   Open a terminal and run:  
   `git clone https://github.com/IIEMSA/prog6221-poe-Khaole-Lesego.git`

2. **Open the solution**  
   Double‑click `CybersecurityChatbot.slnx` in the cloned folder. This will launch Visual Studio.

3. **Build and run**  
   Press **F5** (or click the green **Start** button).  
   The program will:
   - Play a voice greeting (you’ll hear “Lupus online…”).
   - Display the ASCII art logo.
   - Ask for your name.
   - Start a conversation.

4. **What to type**  
   - Try: `how are you`, `what is phishing`, `password tips`, `safe browsing`, `who are you`, `what is cipher`.  
   - To quit: type `exit` or `quit`.

> **Note:** The Media folder (`Media\greeting.wav` and `Media\ascii.txt`) must be present in the build output – they are automatically copied because I set **Copy to Output Directory = Copy if newer**.

---

## 📝 Project Overview

This is a **command‑line chatbot** that meets all Part 1 requirements:

- ✅ Voice greeting (`.wav` file)  
- ✅ ASCII art logo (loaded from `ascii.txt`)  
- ✅ Personalised greeting (asks for name, uses it)  
- ✅ Basic responses for:
  - `how are you`  
  - `purpose` / `what can you do`  
  - `phishing`  
  - `password`  
  - `safe browsing`  
  - `lupus` / `who are you`  
  - `cipher`
- ✅ Random responses (each topic has multiple replies, chosen randomly)  
- ✅ Input validation (empty input triggers a helpful message)  
- ✅ Enhanced console UI (coloured text, headers, separators, typing effect)  
- ✅ Clean code structure (`UIHelper.cs`, `Chatbot.cs`, `Program.cs`)  
- ✅ Git with 6+ meaningful commits  
- ✅ CI workflow (GitHub Actions) that builds and tests the project automatically

  <img width="1919" height="1079" alt="image" src="https://github.com/user-attachments/assets/19baaae5-6fa2-46d1-bce8-290857a72a0d" />
  Workflow Screenshot


---

## 🛠️ My Development Journey

I started with absolutely no coding experience. I followed step‑by‑step instructions, asked a lot of questions, and learned by doing. Here’s a look at how it all came together.

### Errors I Encountered & How I Fixed Them

| Error | What caused it | How I fixed it |
|-------|----------------|----------------|
| **`SoundPlayer` not found** | I was using modern .NET (10.0) which doesn’t include `System.Media` by default. | I installed the NuGet package `System.Windows.Extensions` (right‑click project → Manage NuGet Packages → browse → install). |
| **Nullable warnings (CS8618)** | The `userName` field wasn’t initialised when the class was created. | I declared it as `private string? userName;` (the `?` tells the compiler it may be null). Then in `GreetUser`, I made sure it gets a value before use. |
| **Console window properties only on Windows** | `Console.WindowWidth`, `BufferWidth`, and `WindowHeight` are not supported on Linux/macOS. | I wrapped them in a `#if WINDOWS` preprocessor directive. Now they only run when the target is Windows (the default for my project). |
| **CI workflow failed with .NET version mismatch** | My project targeted .NET 10.0, but the workflow specified `dotnet-version: '9.0.x'`. | I changed the workflow file to `dotnet-version: '10.0.x'`. |
| **ASCII art didn’t display (file not found)** | I hadn’t set **Copy to Output Directory = Copy if newer** for the media files. | I right‑clicked each file in Solution Explorer → Properties → set **Copy to Output Directory** to **Copy if newer**. |
| **Folder structure was messy** | I accidentally placed the solution inside a subfolder, and the `.github` folder was inside the project folder. | I moved everything to the root (where `.git` lives). The solution now sits directly in the root, and `.github` is also at the root. |

### Multimedia Files

- **`greeting.wav`** – I recorded my voice using the Windows Voice Recorder app, then used an online converter to turn the `.m4a` into a WAV file. The file is saved in the `Media` folder.  
- **`ascii.txt`** – I designed a custom logo using [FontB’s ASCII generator](https://www.fontb.com/ascii-generator) and [ManyTools’ image‑to‑ASCII converter](https://manytools.org/hacker-tools/convert-images-to-ascii-art/). I then pasted the result into a text file and added decorative borders.  

### GitHub & CI Setup

I made sure to:

- Commit **at least 6 times** with clear messages (e.g., “Add UIHelper class”, “Add Chatbot class”, “Add media files”, etc.).  
- Set up a **GitHub Actions workflow** (`.github/workflows/build.yml`) that:
  - Restores NuGet packages.
  - Builds the project.
  - Runs tests (there are no tests yet, but the workflow is ready for them).
- Verified the CI passes with a **green check** every time I pushed.


### Here is my Cipher Guard Lupus WalkThrough Youtube Video Link:

- **`CipherGuard Lupus CyberSecurity ChatBot`** – [CipherGuard Lupus CyberSecurity ChatBot](https://youtu.be/L_M070q_SH4) 


## 📚 Resources Used

Throughout this project I relied on several resources to understand concepts, fix errors, and create the artwork.

- **YouTube** – [The video that helped me understand the console typing effect](https://youtu.be/fB8OraROTwk?si=RBJ03JHxw6Gtob_F)  
- **ChatGPT** – I used it to understand error messages, explain C# syntax, and get suggestions for code structure.  
- **Textbooks**  
  - Troelsen, A. & Japikse, P., 2022. *Pro C# 10 with .NET 6: Foundational Principles and Practices in Programming*. 11th ed. Berkeley, CA: Apress.  
  - Stellman, A. & Greene, J., 2022. *Head First C#: A Learner’s Guide to Real‑World Programming with C# and .NET*. 5th ed. Sebastopol, CA: O’Reilly Media.  
- **Websites**  
  - FontB ASCII Generator – https://www.fontb.com/ascii-generator  
  - ManyTools Image to ASCII Art – https://manytools.org/hacker-tools/convert-images-to-ascii-art/  
  - FontB Story Generator – https://www.fontb.com/story-generator (used for brainstorming the chatbot’s voice)  

---

## 📚 Harvard Reference List

Pieterse, H., 2021. The Cyber Threat Landscape in South Africa: A 10‑Year Review. *The African Journal of Information and Communication*, 28(28). doi: https://doi.org/10.23962/10539/32213.  

Troelsen, A. & Japikse, P., 2022. *Pro C# 10 with .NET 6: Foundational Principles and Practices in Programming*. 11th ed. Berkeley, CA: Apress.  

Stellman, A. & Greene, J., 2022. *Head First C#: A Learner’s Guide to Real‑World Programming with C# and .NET*. 5th ed. Sebastopol, CA: O’Reilly Media.  

YouTube, 2026. *C# Console Typing Effect*. Available at: https://youtu.be/fB8OraROTwk?si=RBJ03JHxw6Gtob_F [Accessed 27 March 2026].  

FontB, 2026. *ASCII Art Generator*. Available at: https://www.fontb.com/ascii-generator [Accessed 27 March 2026].  

ManyTools, 2026. *Convert Images to ASCII Art*. Available at: https://manytools.org/hacker-tools/convert-images-to-ascii-art/ [Accessed 27 March 2026].  

FontB, 2026. *Story Generator*. Available at: https://www.fontb.com/story-generator [Accessed 27 March 2026].  

ChatGPT, 2026. Used for debugging, C# explanations, and code suggestions.  

---

## ✅ Final Notes

This project taught me how to think like a programmer – breaking down a problem, writing clean code, using Git, and setting up automated builds. The chatbot may be simple, but it’s a solid foundation for Parts 2 and 3 (where I’ll add a GUI, a task assistant, a quiz, and an activity log).  

If you have any questions or run into issues, feel free to reach out.  

**Stay safe online!**  

– Khaole Lesego
