using System;

public class cardHolder
{
    string cardNum;
    int pin;
    string firstName;
    string lastName;
    double balance;

    public cardHolder(string cardNum, int pin, string firstName, string Lastname, double balance) {
        this.cardNum = cardNum; ; 
        this.pin = pin;
        this.firstName = firstName;
        this.lastName = Lastname;   
        this.balance = balance;
    }

    public string getNum()
    {
        return cardNum;
    }

    public int getPin()
    {
        return pin;
    }

    public string getFirstName()
    {
        return firstName;
    }

    public string getLastName()
    {
        return lastName;
    }

    public double getBalance()
    {
        return balance;
    }

    public void setCardNum(String newCardNum)
    {
        cardNum = newCardNum;
    }

    public void setPin(int newPin)
    {
        pin = newPin;
    }

    public void setFirstName(String newFirstName)
    {
        firstName = newFirstName;
    }

    public void setLastName(String newLastName)
    {
        lastName = newLastName;
    }

    public void setBalance(double newBalance)
    {
        balance = newBalance;
    }

    public static void Main(String[] args)
    {
        void printOptions()
        {
            Console.WriteLine("Choose from one of the following options..");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
        }

        void deposit(cardHolder currentUser)
        {
            Console.WriteLine("How much would you like to deposit? ");
            double deposit = Double.Parse(Console.ReadLine());
            currentUser.setBalance(currentUser.getBalance() + deposit);
            Console.WriteLine("Thanks bot, your new balance is : $" + currentUser.getBalance());
        }

        void withdraw(cardHolder currentUser)
        {
            Console.WriteLine("How much would you like to withdraw?");

            string input = Console.ReadLine();

            if(double.TryParse(input, out double withdraw))
            {

                if(withdraw < 0){
                    Console.WriteLine("You cannot take out a negative number..");
                }
                else if(withdraw > currentUser.getBalance())
                {
                    Console.WriteLine("You are trying to take out more money than you have in your account..Try again.");
                }
                else
                {
                    currentUser.setBalance(currentUser.getBalance() - withdraw);
                    Console.WriteLine($"Successfully taken out money! Your new balance is ${currentUser.getBalance():F2}!");
                }
            } 
            else
            {
                Console.WriteLine("OOPS! You did not input a number..");
            }
        }

        void balance(cardHolder currentUser)
        {
            Console.WriteLine($"Current Balance is ${currentUser.getBalance():F2}");
        }


        List<cardHolder> cardHolders = new List<cardHolder>();
        cardHolders.Add(new cardHolder("1231231321", 1234, "Bob","Ross", 1150.21));
        cardHolders.Add(new cardHolder("1231231322", 1234, "Bob","Ross", 150.00));
        cardHolders.Add(new cardHolder("1231231322", 1234, "Bob","Ross", 230.01));

        //lets prompt the user now

        Console.WriteLine("Welcome to this ATM BOT!");
        Console.WriteLine("Enter your debit card now: ");
        String debitCardNum = "";
        cardHolder currentUser;

        while (true)
        {
            try
            {
                debitCardNum = Console.ReadLine();
                currentUser = cardHolders.FirstOrDefault(a => a.cardNum == debitCardNum);
                if (currentUser != null) { break; }
                else { Console.WriteLine("Not recognized..Try again?"); }

            }
            catch { Console.WriteLine("Card is not recognized..Try again"); }
        }

        Console.WriteLine("Now enter your pin: ");
        int userPin = 0;
        while (true)
        {
            try
            {
                userPin = int.Parse(Console.ReadLine());
                if (currentUser.getPin() == userPin) { break; }
                else { Console.WriteLine("Not correct..Try again?"); }

            }
            catch { Console.WriteLine("Not correct..Try again?"); }
        }

        Console.WriteLine("Welcome " + currentUser.getFirstName() + "! :)");
        int option = 0;

        do
        {
            printOptions();
            try
            {
                option = int.Parse(Console.ReadLine());
                
            }
            catch
            { }
            if (option == 1) { deposit(currentUser); }
            else if (option == 2) { withdraw(currentUser); }
            else if (option == 3) { balance(currentUser); }
            else if (option == 4) { break; }
            else { option = 0; }

        }
        while (option != 4);
        Console.WriteLine("Thank you!");
    }
}