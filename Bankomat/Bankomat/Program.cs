namespace Bankomat
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double balance = 30000;
            int n;

            do
            {

                Console.WriteLine("1 - Teglene");
                Console.WriteLine("2 - Deposit");
                Console.WriteLine("3 - Balance");
                Console.WriteLine("4 - Izhod");
                n = int.Parse(Console.ReadLine());

                switch (n)
                {
                    case 1:
                        Console.Write("Vuvedi suma za telgene: ");
                        double teglene = int.Parse(Console.ReadLine());
                        if (teglene > balance)
                        {
                            Console.WriteLine("Nevalidna suma v smetkata!");
                        }
                        else if (teglene <= 0)
                        {
                            Console.WriteLine("Nevalidna suma za teglene!");
                        }
                        else
                        {
                            balance -= teglene;
                            Console.WriteLine($"Uspeshno iztegleni:{teglene}");
                            Console.WriteLine($"Nov balance: {balance}");
                        }
                        break;

                    case 2:
                        Console.WriteLine("Vuvedi suma za deposit: ");
                        double deposit = int.Parse(Console.ReadLine());
                        if (deposit <= 0)
                        {
                            Console.WriteLine("Nevalidna suma za deposit!");
                        }
                        else
                        {
                            balance += deposit;
                            Console.WriteLine($"Uspeshno depozirani: {deposit}");
                            Console.WriteLine($"Nov balance: {balance}");
                        }
                        break;

                    case 3:
                        Console.WriteLine($"Vashiqt balance e: {balance}");
                        break;

                    case 4:
                        Console.WriteLine("Izhod.");
                        break;

                    default:
                        Console.WriteLine("Nevalidna opciq!");
                        break;
                }
            }
            while (n != 4);
        }
    }
}
