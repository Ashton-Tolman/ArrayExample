namespace ArrayExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int integer = 0;
            string[] fruits = new string[7];
            string[] daysOfTheWeek = ["Sunday","Monday","Tuseday","Wednesday","Thursday", "Friday","Saturday"];
            int[,] array = new int[5, 5];




            /*
            fruits[0] = "apple";
            fruits[1] = "bannana";
            fruits[2] = "pear";
            fruits[3] = "orange";
            fruits[4] = "dragon fruit";
            fruits[5] = "lemon";
            fruits[6] = "kiwi";

            //read all fruits
            for (int i = 0; i < 7; i++)
            {
            Console.WriteLine(fruits[i]);

            }

            //same with no index or need for known length or ammount
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            //get and use properties of variable
            Console.WriteLine($"the length of fruits is:{ fruits.Length}");
            */

            for (int column = 0; column < 5; column++)
            {
                for (int row = 0; row < 5; row++)
                {
                    array[column, row] = column * row;
                }
            }
                    Console.Write(array[3,3]);



            //pause
            Console.Read();
        }
    }
}
