using System.Security.Cryptography.X509Certificates;

namespace Assiment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            //1-Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print 
            // the second price(index 1)

            //double[] prices = [ 25.5, 40.0, 33.75 ];
            //Console.WriteLine(prices[1]);
            #endregion

            #region Question2
            //2-Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and shelf 1 has 1, 4 copies.
            // Print the number of copies on shelf 1, slot 0.
            //int[,] shelfCopies = { { 3,5},{ 1,4} };
            //Console.WriteLine(shelfCopies[1,0]);

            #endregion
            #region Question3
            //3-Write a method called PrintWelcomeMessage that takes no parameters and
            // prints "Welcome to the Library!". Call it from Main.

            // PrintWelcomeMessage();





            #endregion

            #region Question4
            //4-Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code".
            //PrintBookTitle("Clean Code");
            #endregion

            #region Question5
            //5-Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and 
            //print pages afterward. What do you expect to see, and why?

            //int pages = 400;

            //AddBonusPages(pages);
            //Console.WriteLine(pages );

            // i see 400 because i call by value for value type



            #endregion

            #region Question6
            //6-Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it 
            //with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount( prices);
            //Console.WriteLine(prices[0]);
            // i see 20.5 because changes update the same data it memory

            #endregion
            #region Question7
            //7-Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref. Call it and
            // print pages afterward. How is the result different from question 5?

            //int pages = 400;

            //AddBonusPages(ref pages);
            //Console.WriteLine(pages);

            //result is 450 because calling by refrence for value type 
            // i changed apdate in variable and value together


            #endregion
            #region Question8
            //8-Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a new array { 10.0, 12.5, 15.0 }.
            // Call it with your prices array and print prices.Length afterward.


            //ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length);




            #endregion

            #region Question9
            //9-Write a method bool TryGetPrice (string title, out double price) that returns true and sets price to 25.5 if title is "Clean Code",
            // otherwise returns false and sets price to 0. Call it and print the price if found
            //Console.WriteLine("Enter title :");
            //string? title = Console.ReadLine();
            //bool result = TryGetPrice(title!, out double price);
            //if (result) 
            //{ 
            //    Console.WriteLine($"Price: {price}");
            //}
            //else
            //    Console.WriteLine("Not found");
            #endregion
            #region Question10
            //10-Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call it once with only a title, and once passing both a title and pages.
            //PrintBookInfo("clean code");
            //PrintBookInfo("sports", 450);
            #endregion
            #region Question 11
            //11-Using the PrintBookInfo method from the question above, call it by naming the parameters, passing pages before title.
            // PrintBookInfo(pages:20,title:"sports");
            #endregion
            #region Question 12
            //12-Write a method PrintAllTitles(params string[] titles) that prints each title on its own line. Call it with three book titles.
            PrintAllTitles("sports", "foot ball","boxing");
            #endregion



        }
        static void PrintAllTitles(params string[] titles)
        {
            foreach (var title in titles)
            {
                Console.WriteLine(title);

            }
        }



        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine($"title :{title} , pages :{pages}");
        //}












        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //    Console.WriteLine($"title :{title} , pages :{pages}");
        //}




        //public static bool TryGetPrice(string title, out double price)
        //{
        //    if (title == "Clean Code")
        //    {
        //        price = 25.5;
        //        return true;
        //    }

        //    else
        //    {
        //        price = 0;
        //        return false;
        //    }



        //}









        //public static void ReplaceArray(ref double[] prices)
        //{
        //    prices = new[] { 10.0, 12.5, 15.0 };
        //}








        //static void AddBonusPages(ref int pages)
        //{
        //    pages += 50;
        //}



        //static void ApplyDiscount(double[] prices)
        //{
        //     prices[0] -= 5;
        //}



        //static void AddBonusPages(int pages )
        //{
        //    pages += 50;
        //}



        //public static void PrintBookTitle(string title)
        //{
        //    Console.WriteLine("Book title: " + title);
        //}










        //public static void PrintWelcomeMessage()
        //{
        //    Console.WriteLine("Welcome to the Library!");
        //}








    }
}
