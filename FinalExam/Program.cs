//Calling the methods
//Question1();
//Question2();
//Question3();
//Question4();
//Question5();
//Question6();
//Question7();
Question8();

//Declaring the methods
static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My motto is \"Practice makes progress\"");
    System.Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;
    System.Console.WriteLine("Item: " + itemName);
    System.Console.WriteLine("Quantity: " + quantity);
    System.Console.WriteLine("Price: " + price);
    System.Console.WriteLine("In Stock: " + inStock);
}

static void Question3()
{
    System.Console.Write("What is your name? ");
    System.Console.ReadLine();
    System.Console.Write("How old are you? ");
    int age = int.Parse(Console.ReadLine());
    int ageNextYear = age + 1;
    System.Console.Write($"Hello, Maria! Next year you will be {ageNextYear}.");
}

static void Question4()
{
    System.Console.Write("First whole number: ");
    int firstNumber = Convert.ToInt32(Console.ReadLine());
    System.Console.Write("Second whole number: ");
    int secondNumber = Convert.ToInt32(Console.ReadLine());

    //Calculations
    int sum = firstNumber + secondNumber;
    int subtraction = firstNumber - secondNumber;
    int multiplication = firstNumber * secondNumber;
    int division = firstNumber / secondNumber;
    int remainder = firstNumber % secondNumber;

    //Display to the user
    System.Console.WriteLine($"17 + 5 = {sum}");
    System.Console.WriteLine($"17 - 5 = {subtraction}");
    System.Console.WriteLine($"17 * 5 = {multiplication}");
    System.Console.WriteLine($"17 / 5 = {division}");
    System.Console.WriteLine($"17 % 5 = {remainder}");
}

static void Question5()
{
    System.Console.Write("Radious of the circle: ");
    double radiousOfCircle = Convert.ToDouble(Console.ReadLine());

    //Area Calculations
        double area = Math.PI * Math.Pow(radiousOfCircle, 2);
        double areaRounded = Math.Round(area,2);
        Console.WriteLine($"Area: {areaRounded}");
}

static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());
    
    if (score >= 90)
    {
        System.Console.WriteLine("Your grade is A.");
    }
    else if (score >= 80)
    {
        System.Console.WriteLine("Your grade is B.");
    }
    else if (score >= 70)
    {
        System.Console.WriteLine("Your grade is C.");
    }
    else if (score >= 60)
    {
        System.Console.WriteLine("Your grade is D.");
    }
    else
    {
        System.Console.WriteLine("Your grade is F.");
    } 
}

static void Question7()
{
    System.Console.Write("Enter your age: ");
    int age = int.Parse(Console.ReadLine());

    if (age >= 13 && age <= 19)
    {
        System.Console.WriteLine("You are a teenager.");
    }
    else
    {
        System.Console.WriteLine("You are not a teenager.");
    }

 if (age <= 12 || age >= 65)
    {
        System.Console.WriteLine("You get the discount ticket price.");
    }
    else
    {
        System.Console.WriteLine("You pay the regular ticket price.");
    }

}

static void Question8()
{
    string choice = "";
    int attempts = 0;
    System.Console.Write("Enter the magic word: ");
    
    while (choice != "please")
    {
        System.Console.Write("Try again: ");
        choice = Console.ReadLine();
        attempts++;

         if (choice == "please")
    {
        System.Console.WriteLine($"Correct! It took you {attempts} attempts. ");
    } 
    } 
}