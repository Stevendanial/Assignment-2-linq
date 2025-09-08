using System.Collections.Generic;
using System.Security.Cryptography;
using static Assignment_2_linq.ListGenerator;
namespace Assignment_2_linq
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region 1-LINQ - Aggregate Operators
            //-----1-----//

            //var result = from p in ProductsList
            //             group p by p.Category into catg
            //             select new { Category = g.Key, total_untit = catg.Sum(p => p.UnitsInStock) };



            //----2----//

            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             select new { Category = g.Key, MInPrice = g.Min(p => p.UnitPrice) };


            //-----3-----//

            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             let minprice = g.Min(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = g.Key,
            //                 MinPrice = minprice
            //             };




            //----4----//
            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             select new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) };



            //----5----//

            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             let Maxprice = g.Max(p => p.UnitPrice)
            //             select new
            //             {
            //                 Category = g.Key,
            //                 MaxPrice =Maxprice
            //             };



            //----6----//

            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             select new { Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) };



            #endregion




            #region 2-LINQ - Set Operators

            //--1--//

            //var re = (from p in ProductsList
            //          select p.Category).Distinct();


            //foreach(var item in re)
            //    Console.WriteLine(item);



            //---2---//
            //var re = (from p in ProductsList
            //          select p.ProductName[0]
            //    ).Union(from c in CustomersList
            //            select c.CustomerName[0]);



            //---3---//
            //var re = (from p in ProductsList
            //          select p.ProductName[0]
            //    ).Intersect(from c in CustomersList
            //            select c.CustomerName[0]);



            //----4---//

            //var re = (from p in ProductsList
            //          select p.ProductName[0]
            //    ).Except(from c in CustomersList
            //                select c.CustomerName[0]);






            //---5---//

            var re = (from p in ProductsList
                      select p.ProductName[0]
                ).Concat(from c in CustomersList
                        select c.CustomerName[0]);




            #endregion



            #region 3-LINQ - Partitioning Operators

            //---1--//
            //var result = (from c in CustomersList
            //              where c.Region == "WA"
            //              from o in c.Orders
            //              select o).Take(3);


            //---2---//
            //var result = (from c in CustomersList
            //              where c.Region == "WA"
            //              from o in c.Orders
            //              select o).Skip(2);






            //---3---//


            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((num, index) => num >= index);






            //----4---//

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile(n => n % 3 != 0);





            //----5-----//

            // int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((num, index) => num >= index);






            #endregion




            #region 4-LINQ - Quantifiers
            //string[] words = File.ReadAllLines("dictionary_english.txt");



            //----1----//


            //bool reult = (from w in words
            //              where w.Contains("ei")
            //              select w).Any();

            //Console.WriteLine(reult ? "yes found ei" : "no  ei found ");    




            //----2----//

            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             where g.Any(prod => prod.UnitsInStock == 0)
            //             select new
            //             {
            //                 Category = g.Key,
            //                 Products = g
            //             };


            //-----3----//

            //var result = from p in ProductsList
            //             group p by p.Category into g
            //             where g.All(prod => prod.UnitsInStock > 0)
            //             select new { Category = g.Key, Products = g };





            #endregion




            #region 5-LINQ – Grouping Operators
            //-----1-------//

            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result = from n in numbers
            //             group n by n % 5 into g
            //             select new
            //             {
            //                 Remainder = g.Key,
            //                 Numbers = g
            //             };


            //foreach (var grp in result)
            //{
            //    Console.WriteLine($"umber with a reminder of  {grp.Remainder} when divided by 5:");

            //    foreach (var num in grp.Numbers)
            //    {
            //        Console.WriteLine($"{num}");
            //    }
            //}


            //-----2----//

            //var result = from w in words
            //             where !string.IsNullOrEmpty(w)      
            //             group w by w[0] into g             
            //             orderby g.Key                        
            //             select new
            //             {
            //                 FirstLetter = g.Key,
            //                 Words = g
            //             };




            //---3----/

            //String[] Arr = { "from", "salt", "earn", " last", "near", "form" };





            #endregion






            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}

        }
    }
}
