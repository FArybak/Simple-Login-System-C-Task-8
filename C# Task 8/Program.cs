TASK8();

static void TASK8()
{
    /*
     8. Simple Login System
     Ask for a username and password and check whether they match predefined values.
     Concepts: strings, if/else, logical operators.
     Challenge: Display different messages for incorrect username and incorrect password.
     */

    string TureUsername = "admin";
    string TurePassword = "12345";

    Console.Write("Enter your username: ");
    string username = Console.ReadLine();

    Console.Write("Enter your password: ");
    string password = Console.ReadLine();

    if (username == TureUsername && password == TurePassword)
    {
        Console.WriteLine("\nLogin successful!");
    }

    else
    {
        Console.WriteLine("\nLogin FAILED please enter correct username or password!");
    }



}
