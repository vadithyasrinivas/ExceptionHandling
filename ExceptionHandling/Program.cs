namespace ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter first number:");
                int number = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("enter second number");
                int number2 = Convert.ToInt32(Console.ReadLine());

                int result = number / number2;
                Console.WriteLine("The result is: " + result);
            }

            catch (Exception ex)
            {
                Console.WriteLine("it have error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally  Execution completed.");
            }
        }
    }
}
