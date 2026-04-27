using System;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace CybersecurityChatbot;

public partial class MainWindow : Window
{
    private readonly Chatbot _chatbot = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            LoadBannerImage();
            LoadAsciiArt();
            PlayGreeting();
            AddBotMessage("Lupus online. I am CipherGuard Lupus. Ask about passwords, scams, privacy, or how you're feeling.");
        }
        catch (Exception ex)
        {
            AddBotMessage($"Startup warning: {ex.Message}");
        }
    }

    private void LoadBannerImage()
    {
        string bannerPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "lupuschatlogo.jpg");
        if (!File.Exists(bannerPath))
        {
            AddBotMessage("Banner image not found. Place lupuschatlogo.jpg in Images folder.");
            return;
        }

        BannerImage.Source = new BitmapImage(new Uri(bannerPath));
    }

    private void LoadAsciiArt()
    {
        string asciiPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Media", "ascii.txt");
        AsciiTextBox.Text = File.Exists(asciiPath)
            ? File.ReadAllText(asciiPath)
            : "[ascii.txt not found in Media folder]";
    }

    private void PlayGreeting()
    {
        try
        {
            string audioPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Media", "greeting.wav");
            if (!File.Exists(audioPath))
            {
                AddBotMessage("Greeting audio not found. Place greeting.wav in Media folder.");
                return;
            }

            using SoundPlayer player = new(audioPath);
            player.Play();
        }
        catch (Exception ex)
        {
            AddBotMessage($"Could not play greeting sound: {ex.Message}");
        }
    }

    private void SendButton_Click(object sender, RoutedEventArgs e)
    {
        ProcessMessage();
    }

    private void UserInputTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            ProcessMessage();
        }
    }

    private void ProcessMessage()
    {
        try
        {
            string input = UserInputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            AddUserMessage(input);
            string response = _chatbot.GenerateResponse(input);
            AddBotMessage(response);

            UserInputTextBox.Clear();
            UserInputTextBox.Focus();
        }
        catch (Exception ex)
        {
            AddBotMessage($"Unexpected error: {ex.Message}");
        }
    }

    private void AddUserMessage(string message)
    {
        ChatListBox.Items.Add($"You: {message}");
        ScrollChatToBottom();
    }

    private void AddBotMessage(string message)
    {
        ChatListBox.Items.Add($"Lupus: {message}");
        ScrollChatToBottom();
    }

    private void ScrollChatToBottom()
    {
        if (ChatListBox.Items.Count > 0)
        {
            ChatListBox.ScrollIntoView(ChatListBox.Items[^1]);
        }
    }
}
