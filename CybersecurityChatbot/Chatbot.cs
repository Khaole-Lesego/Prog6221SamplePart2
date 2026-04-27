using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CybersecurityChatbot;

/// <summary>
/// Chatbot class contains all conversational logic for CipherGuard Lupus:
/// - keyword detection
/// - random topic responses
/// - follow-up flow using lastTopic
/// - memory and recall with Dictionary
/// - sentiment detection using dynamic keyword lists
/// </summary>
public class Chatbot
{
    private readonly Random _random = new();

    // Keeps track of the most recent topic so "tell me more" can continue context.
    private string _lastTopic = string.Empty;

    // Memory store for user facts (name, concern, interest, etc.).
    private readonly Dictionary<string, string> _memories = new();

    // Topic response library. Each topic has multiple tips and one is chosen randomly.
    private readonly Dictionary<string, List<string>> _topicResponses = new()
    {
        ["password"] = new()
        {
            "Use a long passphrase and avoid reusing passwords across sites.",
            "Enable multi-factor authentication (MFA) for your important accounts.",
            "A password manager helps you generate and store unique passwords securely."
        },
        ["scam"] = new()
        {
            "Scammers create urgency. Slow down and verify with official contact channels.",
            "Never share one-time PINs or verification codes with anyone over chat or phone.",
            "If an offer sounds too good to be true, it usually is."
        },
        ["privacy"] = new()
        {
            "Review app permissions and remove access that is not necessary.",
            "Limit personal details shared publicly on social media profiles.",
            "Use privacy settings on your accounts and keep software updated."
        },
        ["phishing"] = new()
        {
            "Check sender addresses carefully—small spelling changes are common phishing tricks.",
            "Hover over links before clicking to verify the real destination.",
            "Be suspicious of messages asking for urgent payment or account verification."
        },
        ["browsing"] = new()
        {
            "Keep your browser updated to reduce exposure to known vulnerabilities.",
            "Avoid downloading software from pop-ups or unknown websites.",
            "Use trusted security extensions and block dangerous scripts where possible."
        },
        ["lupus"] = new()
        {
            "I am CipherGuard Lupus—your cybersecurity awareness companion.",
            "My goal is to help you spot threats early and build safe digital habits.",
            "Ask me for practical security tips and I will guide you step by step."
        },
        ["cipher"] = new()
        {
            "Ciphers are methods used to protect information by encoding data.",
            "Encryption keeps your information unreadable to unauthorized users.",
            "Strong cryptography is a core layer of cybersecurity defense."
        }
    };

    // Maps keyword fragments to topics.
    private readonly Dictionary<string, string> _keywordToTopic = new()
    {
        ["password"] = "password",
        ["passphrase"] = "password",
        ["scam"] = "scam",
        ["fraud"] = "scam",
        ["privacy"] = "privacy",
        ["private"] = "privacy",
        ["phishing"] = "phishing",
        ["email link"] = "phishing",
        ["browse"] = "browsing",
        ["browser"] = "browsing",
        ["lupus"] = "lupus",
        ["cipher"] = "cipher"
    };

    // Dynamic sentiment keywords: easy to modify at runtime or initialization time.
    private readonly Dictionary<string, List<string>> _sentimentKeywords = new()
    {
        ["worried"] = new() { "worried", "scared", "anxious", "nervous", "stressed" },
        ["curious"] = new() { "curious", "interesting", "tell me more", "how does it work" },
        ["frustrated"] = new() { "frustrated", "angry", "annoying", "useless" }
    };

    public string GenerateResponse(string userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput))
        {
            return "Please type a message so I can help you.";
        }

        string normalized = userInput.Trim().ToLowerInvariant();

        CaptureMemories(normalized, userInput);

        string? sentiment = DetectSentiment(normalized);

        if (IsFollowUpRequest(normalized) && !string.IsNullOrWhiteSpace(_lastTopic))
        {
            return BuildSentimentPrefix(sentiment) + GetTopicResponse(_lastTopic, includeRecall: true);
        }

        string? matchedTopic = FindTopic(normalized);
        if (!string.IsNullOrWhiteSpace(matchedTopic))
        {
            _lastTopic = matchedTopic;
            return BuildSentimentPrefix(sentiment) + GetTopicResponse(matchedTopic, includeRecall: true);
        }

        if (TryBuildMemoryReply(normalized, out string memoryReply))
        {
            return BuildSentimentPrefix(sentiment) + memoryReply;
        }

        return BuildSentimentPrefix(sentiment)
               + "I'm not sure I follow. Try asking about passwords, scams, privacy, or tell me how you're feeling.";
    }

    private void CaptureMemories(string normalized, string original)
    {
        // Capture name: "my name is Alex"
        Match nameMatch = Regex.Match(original, @"\bmy name is\s+(?<name>[A-Za-z]+)", RegexOptions.IgnoreCase);
        if (nameMatch.Success)
        {
            _memories["name"] = nameMatch.Groups["name"].Value.Trim();
        }

        // Capture concern: "I'm worried about online shopping"
        Match concernMatch = Regex.Match(original, @"\b(?:i am|i'm)\s+worried\s+about\s+(?<concern>[^.!?]+)", RegexOptions.IgnoreCase);
        if (concernMatch.Success)
        {
            _memories["concern"] = concernMatch.Groups["concern"].Value.Trim();
        }

        // Capture interest: "I like gaming"
        Match interestMatch = Regex.Match(original, @"\bi\s+(?:like|love|enjoy)\s+(?<interest>[^.!?]+)", RegexOptions.IgnoreCase);
        if (interestMatch.Success)
        {
            _memories["interest"] = interestMatch.Groups["interest"].Value.Trim();
        }

        if (normalized.Contains("online shopping") && !_memories.ContainsKey("concern"))
        {
            _memories["concern"] = "online shopping";
        }
    }

    private string? DetectSentiment(string normalized)
    {
        // Loop through dynamic keyword lists instead of hard-coded if chain.
        foreach (KeyValuePair<string, List<string>> sentimentEntry in _sentimentKeywords)
        {
            foreach (string keyword in sentimentEntry.Value)
            {
                if (normalized.Contains(keyword))
                {
                    return sentimentEntry.Key;
                }
            }
        }

        return null;
    }

    private static bool IsFollowUpRequest(string normalized)
    {
        string[] followUps = { "tell me more", "explain more", "another tip" };
        return followUps.Any(normalized.Contains);
    }

    private string? FindTopic(string normalized)
    {
        foreach (KeyValuePair<string, string> mapping in _keywordToTopic)
        {
            if (normalized.Contains(mapping.Key))
            {
                return mapping.Value;
            }
        }

        return null;
    }

    private string GetTopicResponse(string topic, bool includeRecall)
    {
        if (!_topicResponses.TryGetValue(topic, out List<string>? responses) || responses.Count == 0)
        {
            return "I can share more cybersecurity guidance whenever you're ready.";
        }

        string selected = responses[_random.Next(responses.Count)];

        if (includeRecall && _memories.TryGetValue("concern", out string? concern) && _random.Next(100) < 40)
        {
            return $"Earlier you mentioned being worried about {concern}. {selected}";
        }

        return selected;
    }

    private bool TryBuildMemoryReply(string normalized, out string reply)
    {
        if (normalized.Contains("what is my name") && _memories.TryGetValue("name", out string? name))
        {
            reply = $"You told me your name is {name}.";
            return true;
        }

        if (normalized.Contains("what do i like") && _memories.TryGetValue("interest", out string? interest))
        {
            reply = $"Earlier you mentioned you enjoy {interest}.";
            return true;
        }

        if (_memories.TryGetValue("concern", out string? concern))
        {
            reply = $"Earlier you mentioned being worried about {concern}—a strong tip is to use trusted payment methods and enable transaction alerts.";
            return true;
        }

        reply = string.Empty;
        return false;
    }

    private static string BuildSentimentPrefix(string? sentiment)
    {
        return sentiment switch
        {
            "worried" => "I hear your concern, and you're not alone. ",
            "curious" => "Great question—your curiosity is a cybersecurity superpower. ",
            "frustrated" => "I can sense the frustration. Let's simplify this together. ",
            _ => string.Empty
        };
    }
}
