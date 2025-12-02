using static LINQ_01.ListGenerator;

namespace LINQ_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Restriction Operators 

            #region Q1
            //var result = ProductsList.Where(P => P.UnitsInStock == 0).ToList(); 
            #endregion

            #region Q2
            //var result = ProductsList.Where(P => P.UnitsInStock > 0 && P.UnitPrice > 3.00M).ToList();

            //var result = from P in ProductsList
            //             where P.UnitsInStock > 0 && P.UnitPrice > 3.00M 
            //             select P;
            #endregion

            #region Q3
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr.Select((P, I) => new { Name = P, value = I }).Where(X => X.Name.Length < X.value);


            #endregion

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion


            #region LINQ - Element Operators
            #region Q1
            //var result = ProductsList.FirstOrDefault();
            //Console.WriteLine(result);
            #endregion

            #region Q2
            //var result = ProductsList.FirstOrDefault(P => P.UnitPrice > 1000);
            //Console.WriteLine(result);
            #endregion

            #region Q3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Where(P => P > 5).FirstOrDefault();
            //Console.WriteLine(result);
            #endregion

            #endregion


            #region LINQ - Aggregate Operators

            #region Q1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count(P => P % 2 == 1);
            //Console.WriteLine(result);

            #endregion

            #region Q2
            //var result = CustomersList.Select(P => new { Name = P.CustomerName, Orders = P.Orders.Count() });
            //foreach (var item in result) 
            //    Console.WriteLine(item);

            #endregion

            #region Q3
            //var result = ProductsList.Select(P => new { category = P.Category, Product = P.Category.Count() });
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum(x => x);
            //Console.WriteLine(result);

            #endregion

            //string[] word = File.ReadAllLines("dictionary_english.txt");

            #region Q5
            //int SumOfChars = word.Sum(x =>  x.Length);
            //Console.WriteLine(SumOfChars);
            #endregion

            #region Q6
            //var shortest = word.Min(x => x.Length);
            //Console.WriteLine(shortest);

            //var i = (from p in word
            //        select p.Length).Min();
            //Console.WriteLine(i);
            #endregion

            #region Q7
            //var longest = word.Max(x => x.Length);
            //Console.WriteLine(longest);

            //var i = (from p in word
            //         select p.Length).Max();
            //Console.WriteLine(i);
            #endregion

            #region Q8
            //var Avg = word.Average(x => x.Length);
            //Console.WriteLine(Avg);

            //var i = (from p in word
            //         select p.Length).Average();
            //Console.WriteLine(i);
            #endregion
            #endregion

            #region LINQ - Ordering Operators

            #region Q1
            //var result = ProductsList.OrderBy(x => x.ProductName);
            //foreach (var item in result)
            //    Console.WriteLine(item); 
            #endregion

            #region Q2

            #endregion

            #region Q3
            //var result = ProductsList.OrderByDescending(x => x.UnitsInStock).ToList();
            //foreach (var unit in result)
            //    Console.WriteLine(unit);
            #endregion

            #region Q4
            //var result = ProductsList.OrderBy(x => x.UnitsInStock).ThenBy( x => x).ToList();
            //foreach (var unit in result)
            //    Console.WriteLine(unit);
            #endregion

            #region Q5
            //var result = ProductsList.OrderBy(P => P.ProductName.Length).ThenBy(P => P.ProductName.ToLower());
            //foreach ( var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region Q6
            //var result = ProductsList.OrderBy(P => P.Category).ThenByDescending(P => P.UnitPrice).ToList();
            //foreach ( var item in result ) 
            //    Console.WriteLine(item);
            #endregion

            #region Q7
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(P => P.Length).ThenBy(P => P.ToLower());
            //foreach ( var item in result ) 
            //    Console.WriteLine(item);
            #endregion

            #region Q8
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(P => P.Length > 1 && P[1] == 'i').Reverse();
            //foreach (string str in result) 
            //    Console.WriteLine(str);

            #endregion

            #endregion

            #region LINQ – Transformation Operators

            #region Q1
            //var result = from P in ProductsList
            //             select P.ProductName;
            //foreach( var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q2
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(P => new { Upper = P.ToUpper(), Lower = P.ToLower() });
            //foreach( var item in result ) 
            //    Console.WriteLine(item);
            #endregion

            #region Q3
            //var result = from P in ProductsList
            //             select new
            //             {
            //                 P.ProductName,
            //                 Price = P.UnitPrice,
            //             };
            //foreach(var item in result) 
            //    Console.WriteLine(item);
            #endregion

            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((P , I) => P == I);
            //foreach( var i in result ) 
            //    Console.WriteLine(i);
            #endregion

            #region Q5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var numbers = from a in numbersA
            //              from b in numbersB
            //              where a < b
            //              select new { A = a, B = b };
            //foreach (var a in numbers)
            //    Console.WriteLine($"{a.A} is less than {a.B}");

            #endregion

            #region Q6  
            //var result = CustomersList.SelectMany(p => p.Orders).Where(p => p.Total > 500.00M);
            //foreach(var item in result) 
            //    Console.WriteLine(item);
            #endregion

            #region Q7
            //var result = CustomersList.SelectMany(p => p.Orders).Where(p => p.OrderDate.Year >= 1998);
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #endregion


        }
    }
}
