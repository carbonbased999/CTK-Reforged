// Core Tool Kit Reforged

void CTKR(string username)
{
    // Account notes file
    string notesFile = "notes_" + username + ".txt";

    while (true)
    {
        Console.WriteLine("Enter a command, Available: calculator, notetaker, notelister, exit");
        string command = Console.ReadLine().ToLower();

        // Calculator tool
        if (command == "calculator")
        {
            // Initialization message
            Console.WriteLine("Starting Calculator...");

            // First number
            Console.WriteLine("Enter your first number: ");
            int nb1 = int.Parse(Console.ReadLine());

            // Second number
            Console.WriteLine("Enter your second number: ");
            int nb2 = int.Parse(Console.ReadLine());

            // Sum
            int sum = nb1 + nb2;

            // Result
            Console.WriteLine("Their sum is " + sum);
        }

        // Note tool
        if (command == "notetaker")
        {
            // Note creation
            Console.WriteLine("Enter a note: ");
            string note = Console.ReadLine();

            // Save note
            File.AppendAllText(notesFile, note + Environment.NewLine);
            Console.WriteLine("Note saved!");
        }

        // Note lister
        if (command == "notelister")
        {
            // Check notes
            if (File.Exists(notesFile))
            {
                // Load notes
                string notes = File.ReadAllText(notesFile);

                // Show notes
                Console.WriteLine("Your notes:");
                Console.WriteLine(notes);
            }
            else
            {
                Console.WriteLine("No notes found.");
            }
        }

        // Exit
        if (command == "exit")
        {
            Console.WriteLine("Exiting CTK...");
            break;
        }
    }
}

// Greeting
Console.WriteLine("Welcome to CTK Reforged! Login or register? ");
string loginorregister = Console.ReadLine().ToLower();

// Register
if (loginorregister == "register")
{
    // Username creation
    Console.WriteLine("Enter a username: ");
    string username = Console.ReadLine();

    // Password creation
    Console.WriteLine("Enter a password: ");
    string password = Console.ReadLine();

    // Save credentials
    File.AppendAllText("credentials.txt", username + ":" + password + Environment.NewLine);

    Console.WriteLine("Account registered!");

    // Start CTKR
    CTKR(username);
}

// Login
if (loginorregister == "login")
{
    // Check if credentials exist
    if (File.Exists("credentials.txt"))
    {
        // Ask for username
        Console.WriteLine("Enter your username: ");
        string storedusername = Console.ReadLine();

        // Ask for password
        Console.WriteLine("Enter your password: ");
        string storedpassword = Console.ReadLine();

        // Load credentials
        string[] credentials = File.ReadAllLines("credentials.txt");

        // Check accounts
        bool loginSuccess = false;

        foreach (string account in credentials)
        {
            string[] accountDetails = account.Split(':');

            if (accountDetails.Length == 2)
            {
                string username = accountDetails[0];
                string password = accountDetails[1];

                if (storedusername == username && storedpassword == password)
                {
                    loginSuccess = true;
                    break;
                }
            }
        }

        // Login result
        if (loginSuccess)
        {
            Console.WriteLine("Login successful!");

            // Start CTKR
            CTKR(storedusername);
        }
        else
        {
            Console.WriteLine("Login failed.");
        }
    }
    else
    {
        Console.WriteLine("No accounts found. Please register first.");
    }
}
