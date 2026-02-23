namespace SyntaxSugarCSharp_72;

class Program
{
    static void Main(string[] args)
    {
        //explicit typing
        string word = "hello";
        string password;
        
        //inferred typing
        var thing = true;
        //cannot just declare inferred typed variables
        //var password;
        
        //ternary operator - inline if statement

        var age = 32;

        // if (age >= 18)
        // {
        //     Console.WriteLine("You are an adult.");
        // }
        // else
        // {
        //     Console.WriteLine("You are a minor.");
        // }

        Console.WriteLine(age >= 18 ? "You are an adult." : "You are a minor.");
        
        //string interpolation vs string concatenation

        var name = "Seth";
        
        //string interpolation
        Console.WriteLine($"My name is {name}.");
        
        //string concatenation
        Console.WriteLine("My name is" + " " + name + ".");
    }
}