using System;
using System.Collections;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace POE2
{
    public partial class MainWindow : Window
    {
        // Arrays
        ArrayList reply = new ArrayList();
        ArrayList ignore = new ArrayList();

        // Username
        string username = string.Empty;

        // Random object
        Random random = new Random();

        // Current topic memory
        string currentTopic = "";

        public MainWindow()
        {
            InitializeComponent();

            // Load chatbot data
            new respond(reply, ignore);

            // Play voice
            PlayVoice();
        }

        
        // VOICE METHOD
      

        private void PlayVoice()
        {
            try
            {
                string path =
                    AppDomain.CurrentDomain.BaseDirectory;

                string fullPath =
                    System.IO.Path.Combine(
                    path,
                    "New_Recording.wav");

                SoundPlayer player =
                    new SoundPlayer(fullPath);

                player.Load();

                player.Play();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        
        // SEND BUTTON
        

        private async void send(object sender, RoutedEventArgs e)
        {
            string questions =
                question.Text.ToLower().Trim();

            // Empty question
            if (string.IsNullOrWhiteSpace(questions))
            {
                error_method(
                    "Chatbot",
                    "Please enter a cybersecurity question.");

                return;
            }

            // Show user message
            error_method(username, questions);

            
            // SAVE MEMORY
           

            if (questions.Contains("interested in"))
            {
                SaveToFile(questions);
            }

            
            // RECALL MEMORY
            

            else if (questions.Contains("favorite topic") ||
                     questions.Contains("favourite topic"))
            {
                string memoryFile =
                    username + "_memory.txt";

                if (File.Exists(memoryFile))
                {
                    string savedTopic =
                        File.ReadAllText(memoryFile);

                    error_method(
                        "Chatbot",
                        "Your favorite topic is: "
                        + savedTopic);
                }

                else
                {
                    error_method(
                        "Chatbot",
                        "I do not know your favorite topic yet.");
                }

                question.Clear();

                return;
            }

            
            // FOLLOW-UP MEMORY
            

            bool moreInfo =
                questions.Contains("tell me more") ||
                questions.Contains("more info") ||
                questions.Contains("explain more") ||
                questions.Contains("i dont understand");

            
            // DETECT SENTIMENT
            

            string sentimentResponse =
                DetectSentiment(questions);

            
            // DETECT TOPIC
            

            string topic =
                DetectTopic(questions);

            // Continue previous topic
            if (string.IsNullOrWhiteSpace(topic)
                && moreInfo
                && !string.IsNullOrWhiteSpace(currentTopic))
            {
                topic = currentTopic;
            }

            
            // GENERATE RESPONSE
           

            if (!string.IsNullOrWhiteSpace(topic))
            {
                currentTopic = topic;

                // Typing effect
                error_method(
                    "Chatbot",
                    "Scanning cybersecurity database...");

                // Delay
                await Task.Delay(1500);

                // Remove typing message
                chats.Items.RemoveAt(
                    chats.Items.Count - 1);

                // Build response
                string botResponse =
                    BuildResponse(topic);

                // Final response
                string finalResponse = "";

                // Combine sentiment + cybersecurity response
                if (!string.IsNullOrWhiteSpace(sentimentResponse))
                {
                    finalResponse =
                        sentimentResponse +
                        "\n\n" +
                        botResponse;
                }

                else
                {
                    finalResponse =
                        botResponse;
                }

                // Display response
                error_method(
                    "Chatbot",
                    finalResponse);
            }

            else
            {
                // If only sentiment exists
                if (!string.IsNullOrWhiteSpace(sentimentResponse))
                {
                    error_method(
                        "Chatbot",
                        sentimentResponse);
                }

                else
                {
                    error_method(
                        "Chatbot",
                        "I am built to answer cybersecurity-related questions.");
                }
            }

            question.Clear();
        }

        
        // BUILD RANDOM RESPONSE
        

        public string BuildResponse(string topic)
        {
            ArrayList foundResponses =
                new ArrayList();

            foreach (string answer in reply)
            {
                if (answer.Contains(topic))
                {
                    foundResponses.Add(answer);
                }
            }

            // Random response
            if (foundResponses.Count > 0)
            {
                int index =
                    random.Next(foundResponses.Count);

                string response =
                    foundResponses[index].ToString();

                return response;
            }

            return "I do not understand that topic.";
        }

       
        // DETECT TOPIC
       

        public string DetectTopic(string message)
        {
            if (message.Contains("password"))
            {
                return "password";
            }

            else if (message.Contains("phishing"))
            {
                return "phishing";
            }

            else if (message.Contains("vpn"))
            {
                return "vpn";
            }

            else if (message.Contains("firewall"))
            {
                return "firewall";
            }

            else if (message.Contains("fraud"))
            {
                return "fraud";
            }

            else if (message.Contains("cybersecurity"))
            {
                return "cybersecurity";
            }

            else if (message.Contains("hacked"))
            {
                return "hacked account";
            }

            return "";
        }

      
        // DETECT SENTIMENT
       

        public string DetectSentiment(string message)
        {
            // Worried
            if (message.Contains("worried") ||
                message.Contains("scared") ||
                message.Contains("afraid") ||
                message.Contains("nervous"))
            {
                return
                "It's completely understandable to feel that way. " +
                "Cyber threats can be stressful, but I can help you stay safe.";
            }

            // Frustrated
            else if (message.Contains("frustrated") ||
                     message.Contains("angry") ||
                     message.Contains("annoyed"))
            {
                return
                "I understand this situation can be frustrating. " +
                "Let's work through the cybersecurity issue together.";
            }

            // Curious
            else if (message.Contains("curious") ||
                     message.Contains("interested") ||
                     message.Contains("want to know"))
            {
                return
                "That's great! Learning about cybersecurity is an excellent way to stay protected online.";
            }

            // Confused
            else if (message.Contains("confused") ||
                     message.Contains("dont understand") ||
                     message.Contains("lost"))
            {
                return
                "No worries. Cybersecurity can seem complicated at first, " +
                "but I will explain it step by step.";
            }

            return "";
        }

        
        // SAVE MEMORY TO FILE
        

        public void SaveToFile(string message)
        {
            string topic = "";

            // Remove unnecessary words
            topic = message.Replace(
                "i am interested in", "");

            topic = topic.Replace(
                "im interested in", "");

            topic = topic.Replace(
                "interested in", "");

            // Remove spaces
            topic = topic.Trim();

            // Create file per user
            string memoryFile =
                username + "_memory.txt";

            // Save topic
            File.WriteAllText(
                memoryFile,
                topic);

            // Save current topic
            currentTopic = topic;

            // Confirmation message
            error_method(
                "Chatbot",
                "I will remember that your favorite topic is "
                + topic);
        }

        
        // CHAT DISPLAY METHOD
       

        private void error_method(
            string name,
            string message)
        {
            Border bubble =
                new Border
                {
                    Background =
                        name == "Chatbot"
                        ? Brushes.MediumPurple
                        : Brushes.DeepPink,

                    CornerRadius =
                        new CornerRadius(15),

                    Padding =
                        new Thickness(10),

                    Margin =
                        new Thickness(5),

                    MaxWidth = 400
                };

            TextBlock text =
                new TextBlock
                {
                    Text =
                        name + " : " + message,

                    Foreground =
                        Brushes.White,

                    FontSize = 15,

                    TextWrapping =
                        TextWrapping.Wrap
                };

            bubble.Child = text;

            chats.Items.Add(bubble);

            // Auto scroll
            chats.ScrollIntoView(
                chats.Items[chats.Items.Count - 1]);
        }

       
        // USERNAME SUBMIT
        

        private void submit_name(
            object sender,
            RoutedEventArgs e)
        {
            string filename =
                "user_names.txt";

            // Create file if missing
            if (!File.Exists(filename))
            {
                File.AppendAllText(
                    filename,
                    "auto_create\n");
            }

            string name =
                user_name.Text.ToString();

           
            // ERROR HANDLING
            

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter your name first.",
                    "Input Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool found =
                check_name(name);

            // New user
            if (!found)
            {
                File.AppendAllText(
                    filename,
                    name + "\n");

                error_method(
                    "Chatbot",
                    "Hey " + name +
                    " Welcome to AI Cybersecurity");
            }

            // Existing user
            else
            {
                error_method(
                    "Chatbot",
                    "Hey " + name +
                    " Welcome back, how can I help you?");
            }

            // Show chat screen
            name_grid.Visibility =
                Visibility.Hidden;

            chats_grid.Visibility =
                Visibility.Visible;

            // Store username
            username = name;

            // Load old memory silently
            string memoryFile =
                username + "_memory.txt";

            if (File.Exists(memoryFile))
            {
                currentTopic =
                    File.ReadAllText(memoryFile);
            }
        }

       
        // CHECK USERNAME
       

        private Boolean check_name(string name)
        {
            string filename =
                "user_names.txt";

            bool found_name = false;

            string[] names =
                File.ReadAllLines(filename);

            foreach (string name_found in names)
            {
                if (name_found.ToLower()
                    == name.ToLower())
                {
                    found_name = true;
                }
            }

            return found_name;
        }
    }
}