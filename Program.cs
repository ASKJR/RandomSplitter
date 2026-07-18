string? entity1, entity2;
int amountOfItems = 0;
List<string> items = [];
Console.WriteLine("Please enter the first entity name:");
entity1 = Console.ReadLine();
Console.WriteLine("Please enter the second entity name:");
entity2 = Console.ReadLine();
Console.WriteLine("Please enter the items to be splitted between the two entities (type \"exit\" to stop):");
while (true)
{
    var item = Console.ReadLine()!;
    if (item == "exit") {  break; }
    items.Add(item);
}
items = [..items.Shuffle()];
amountOfItems = items.Count;
if (amountOfItems % 2 == 0)
{
    var halfAmountOfItems = amountOfItems / 2;
    var itemsForEntity1 = items.Take(halfAmountOfItems);
    var itemsForEntity2 = items.TakeLast(halfAmountOfItems);
    Console.WriteLine($"Items assigned for {entity1}: {string.Join(",",itemsForEntity1)}");
    Console.WriteLine($"Items assigned for {entity2}: {string.Join(",", itemsForEntity2)}");
}
else
{
    string [] entities = {entity1!, entity2! };
    entities = [..entities.Shuffle()];
    var itemsForEntity1 = items.Take((amountOfItems%2)+(amountOfItems/2));
    var itemsForEntity2 = items.TakeLast((amountOfItems / 2));
    Console.WriteLine($"Items assigned for {entities[0]}: {string.Join(",", itemsForEntity1)}");
    Console.WriteLine($"Items assigned for {entities[1]}: {string.Join(",", itemsForEntity2)}");
}