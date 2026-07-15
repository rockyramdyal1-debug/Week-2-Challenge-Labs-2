namespace LoginSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            //Define credentials
            string userName = "user1";
            string password = "password123";

            int attempts = 0;
            int maxAttempts = 3;
            bool loginSuccess = false;

            Console.WriteLine("Welcome to the Login System!");

            //While loop to allow multiple login attempts
            while (attempts < maxAttempts)
            {
                Console.WriteLine("Enter User ID");
                string inputUsername = Console.ReadLine();

                Console.WriteLine("Enter Password");
                string inputPassword = Console.ReadLine();

                //Validate credentials
                if (inputUsername == userName && inputPassword == password)
                {
                    loginSuccess = true;
                    break;
                }
                else
                {
                    attempts = attempts + 1;
                    int remaining = maxAttempts - attempts;
                    Console.WriteLine($"Invalid credentials. You have {remaining} attempts left.");

                }
            }
            if ( loginSuccess )
            {
                Console.WriteLine("Login successful! Welcome!");
            }
            else
            {
                Console.WriteLine("Login Failed. You have enter the wrong username and or password 3 times");
            }
            // Wait for user input before closing the console
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();

        }
    }
}
