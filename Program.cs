using CustomListTask;

CustomList<string> names=new CustomList<string>();
names.Add("Faxri");
names.Add("Terlan");
names.Add("Zahida");
names.Add("Amin");

Console.WriteLine("Elave etdikdden sonra");
for (int i = 0; i < names.Count; i++)
    Console.WriteLine(names[i]);


names.AddRange(new string[] { "Emrah", "Seid" });
Console.WriteLine("AddRange sonrasi");
for (int i = 0; i < names.Count; i++)
    Console.WriteLine(names[i]);


names.Insert(2, "Fidan");
Console.WriteLine("Insert--Indexe gore elave edir");
for(int i=0; i<names.Count; i++)
    Console.WriteLine(names[i]);

names.RemoveAt(1);
Console.WriteLine("RemoveAt--Indekse gore silir");
for (int i = 0; i < names.Count; i++)
    Console.WriteLine(names[i]);

names.Remove("Faxri");
Console.WriteLine("Remove Faxri");
for(int i=0;i<names.Count;i++)
    Console.WriteLine(names[i]);

names.Clear();
Console.WriteLine("Clear metodundan sonrasi");
Console.WriteLine($"Count:{names.Count},Capacity:{names.Capacity}");
