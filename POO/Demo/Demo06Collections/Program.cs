

#region List

List<int> nombrePairs = new List<int>() {2,4,6,8};

nombrePairs.Add(10);

foreach (var pair in nombrePairs)
{
    Console.WriteLine(pair);
}

List<string> prenoms = new List<string>();

prenoms.Add("Toto");
prenoms.Add("Tata");
prenoms.Add("Titi");
prenoms.Add("Tutu");

prenoms.Remove("Titit");
int Index = 0;
if(Index < prenoms.Count)
{
    prenoms.RemoveAt(Index);
}

Console.WriteLine(prenoms[0]);


#endregion

#region HasSet

HashSet<string> set = new HashSet<string>();
set.Add("Java");
set.Add("Python");
set.Add("Python3");
set.Add("C++");
set.Add("C++");
set.Add("C++");
Console.WriteLine("HashSet : "+ string.Join(", ",set));
//foreach (var langage in set)
//{
//    Console.WriteLine( langage);
//}

SortedSet<string> sortedSet = new SortedSet<string>();
sortedSet.Add("Java");
sortedSet.Add("Python");
sortedSet.Add("Python3");
sortedSet.Add("C++");
sortedSet.Add("C++");
sortedSet.Add("C++");
Console.WriteLine("HashSet : " + string.Join(", ", sortedSet));


Console.WriteLine("1er element : "+sortedSet.First());
Console.WriteLine("dernier element : "+sortedSet.Last());
Console.WriteLine("Sous ensemble avant pyhton "+ string.Join(", ", sortedSet.GetViewBetween(sortedSet.First(), "Pyhton")));
#endregion

#region Dictionaire

Dictionary<string,int> panier = new Dictionary<string,int>();

panier.Add("Pomme", 5);
panier.Add("Poire", 3);
panier.Add("Peche", 3);
panier.Add("Banane", 3);

if (!panier.ContainsKey("Pomme"))
{
    panier.Add("Pomme", 10);
}
else
{
    panier["Pomme"] += 2;
}

Console.WriteLine("1. nombre d'entrées du dictionaire : "+ panier.Count);
Console.WriteLine("2. valeur associé a pomme : " + panier["Pomme"]);
Console.WriteLine("3. verifier la presence d'un clé : " + panier.ContainsKey("Ananas"));
Console.WriteLine("4. suppresion d'une clé : " + panier.Remove("Poire"));


Console.WriteLine("=== affichage du dictionaire ===");
foreach (KeyValuePair<string,int> entry in panier)
{
    Console.WriteLine(entry);
    Console.WriteLine("Clé :" + entry.Key);
    Console.WriteLine("Value : "+entry.Value);
}

#endregion