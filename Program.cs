using ASSLINQ;
using Day_01_G03;

var products = ListGenerators.ProductList;
var customers = ListGenerators.CustomerList;
var numbers = new[] { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
var dictionaryWords = File.ReadAllLines("dictionary_english.txt");

PrintSection("LINQ - Element Operators");
Print("First product out of stock", products.First(product => product.UnitsInStock == 0));
var firstProductOver1000 = products.FirstOrDefault(product => product.UnitPrice > 1000);
Print("First product priced over 1000 (null if none)", firstProductOver1000?.ToString() ?? "null");
Print("Second number greater than 5", numbers.Where(number => number > 5).ElementAt(1));

PrintSection("LINQ - Aggregate Operators");
Print("Odd number count", numbers.Count(number => number % 2 != 0));
Console.WriteLine("Orders per customer:");
foreach (var customer in customers)
    Console.WriteLine($"  {customer.CustomerName}: {customer.Orders.Length}");
Console.WriteLine("Products per category:");
foreach (var group in products.GroupBy(product => product.Category))
    Console.WriteLine($"  {group.Key}: {group.Count()}");
Print("Sum of numbers", numbers.Sum());
Print("Dictionary word count", dictionaryWords.Length);
Print("Total characters in dictionary words", dictionaryWords.Sum(word => word.Length));
Print("Shortest dictionary word length", dictionaryWords.Min(word => word.Length));
Print("Longest dictionary word length", dictionaryWords.Max(word => word.Length));
Print("Average dictionary word length", dictionaryWords.Average(word => word.Length).ToString("F2"));
Console.WriteLine("Units in stock per category:");
foreach (var group in products.GroupBy(product => product.Category))
    Console.WriteLine($"  {group.Key}: {group.Sum(product => product.UnitsInStock)}");
Console.WriteLine("Cheapest unit price per category:");
foreach (var group in products.GroupBy(product => product.Category))
    Console.WriteLine($"  {group.Key}: {group.Min(product => product.UnitPrice):C}");
Console.WriteLine("Cheapest products per category (query syntax with let):");
var cheapestProducts = from product in products
                       group product by product.Category into categoryProducts
                       let minimumPrice = categoryProducts.Min(product => product.UnitPrice)
                       from product in categoryProducts
                       where product.UnitPrice == minimumPrice
                       select product;
foreach (var product in cheapestProducts)
    Console.WriteLine($"  {product.Category}: {product.ProductName} ({product.UnitPrice:C})");
Console.WriteLine("Most expensive unit price per category:");
foreach (var group in products.GroupBy(product => product.Category))
    Console.WriteLine($"  {group.Key}: {group.Max(product => product.UnitPrice):C}");
Console.WriteLine("Most expensive products per category:");
foreach (var group in products.GroupBy(product => product.Category))
{
    var maximumPrice = group.Max(product => product.UnitPrice);
    foreach (var product in group.Where(product => product.UnitPrice == maximumPrice))
        Console.WriteLine($"  {group.Key}: {product.ProductName} ({product.UnitPrice:C})");
}
Console.WriteLine("Average unit price per category:");
foreach (var group in products.GroupBy(product => product.Category))
    Console.WriteLine($"  {group.Key}: {group.Average(product => product.UnitPrice):C}");

PrintSection("LINQ - Set Operators");
Console.WriteLine("Unique product categories:");
foreach (var category in products.Select(product => product.Category).Distinct())
    Console.WriteLine($"  {category}");
var productInitials = products.Select(product => product.ProductName[0]);
var customerInitials = customers.Select(customer => customer.CustomerName[0]);
PrintSequence("Union of product/customer initials", productInitials.Union(customerInitials));
PrintSequence("Common product/customer initials", productInitials.Intersect(customerInitials));
PrintSequence("Product initials absent from customer initials", productInitials.Except(customerInitials));
var allNames = products.Select(product => product.ProductName).Concat(customers.Select(customer => customer.CustomerName));
PrintSequence("Last three characters of every product/customer name", allNames.Select(name => name.Length >= 3 ? name[^3..] : name));

PrintSection("LINQ - Partitioning Operators");
var washingtonOrders = customers.Where(customer => customer.Region == "WA").SelectMany(customer => customer.Orders);
Console.WriteLine("First 3 Washington orders:");
foreach (var order in washingtonOrders.Take(3))
    Console.WriteLine($"  {order}");
Console.WriteLine("Washington orders after skipping the first 2:");
foreach (var order in washingtonOrders.Skip(2))
    Console.WriteLine($"  {order}");
PrintSequence("TakeWhile number is not less than its index", numbers.TakeWhile((number, index) => number >= index));
PrintSequence("SkipWhile numbers are not divisible by 3", numbers.SkipWhile(number => number % 3 != 0));
PrintSequence("SkipWhile number is not less than its index", numbers.SkipWhile((number, index) => number >= index));

PrintSection("LINQ - Quantifiers");
Print("Any dictionary word contains 'ei'", dictionaryWords.Any(word => word.Contains("ei", StringComparison.Ordinal)));
Console.WriteLine("Categories with at least one out-of-stock product:");
foreach (var group in products.GroupBy(product => product.Category).Where(group => group.Any(product => product.UnitsInStock == 0)))
{
    Console.WriteLine($"  {group.Key}:");
    foreach (var product in group)
        Console.WriteLine($"    {product.ProductName} (stock: {product.UnitsInStock})");
}
Console.WriteLine("Categories where all products are in stock:");
foreach (var group in products.GroupBy(product => product.Category).Where(group => group.All(product => product.UnitsInStock > 0)))
{
    Console.WriteLine($"  {group.Key}:");
    foreach (var product in group)
        Console.WriteLine($"    {product.ProductName} (stock: {product.UnitsInStock})");
}

PrintSection("LINQ - Grouping Operators");
var remainderGroups = Enumerable.Range(0, 16).GroupBy(number => number % 5);
foreach (var group in remainderGroups)
    Console.WriteLine($"Remainder {group.Key}: {string.Join(", ", group)}");
Console.WriteLine("Dictionary words grouped by first letter (count and up to 5 examples):");
foreach (var group in dictionaryWords.Where(word => word.Length > 0).GroupBy(word => char.ToUpperInvariant(word[0])).OrderBy(group => group.Key))
    Console.WriteLine($"  {group.Key}: {group.Count()} words - {string.Join(", ", group.Take(5))}");
var anagramWords = new[] { "from", "salt", "earn", " last", "near", "form" };
Console.WriteLine("Anagram groups (whitespace trimmed):");
foreach (var group in anagramWords.GroupBy(word => word, new AnagramComparer()))
    Console.WriteLine($"  {string.Join(", ", group)}");

static void PrintSection(string title)
{
    Console.WriteLine();
    Console.WriteLine(new string('=', title.Length));
    Console.WriteLine(title);
    Console.WriteLine(new string('=', title.Length));
}

static void Print<T>(string label, T value) => Console.WriteLine($"{label}: {value}");

static void PrintSequence<T>(string label, IEnumerable<T> values) =>
    Console.WriteLine($"{label}: {string.Join(", ", values)}");

sealed class AnagramComparer : IEqualityComparer<string>
{
    private static string Normalize(string value) => new(value.Trim().OrderBy(character => character).ToArray());

    public bool Equals(string left, string right) =>
        StringComparer.Ordinal.Equals(left is null ? null : Normalize(left), right is null ? null : Normalize(right));

    public int GetHashCode(string value) => StringComparer.Ordinal.GetHashCode(Normalize(value));
}
