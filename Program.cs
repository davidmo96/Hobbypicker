
for (int i = 0; i < 10; i++)
{

Console.WriteLine("Vennligst oppgi navnet ditt.");
var name = Console.ReadLine();
Console.WriteLine($"{name}! Få ræva di av dette elektroniske redksapet ditt og gjør noe nyttig for engangsskyld!" );
string stilling = "";
PickHobby();
Console.WriteLine($"Vi har jo alltid ønsket at du skulle bli {stilling}, akkurat som din bestefar var.");

string PickHobby()
{
    Random rand = new Random();
    var randomNumber = rand.Next(0,5);
    if (randomNumber == 0)
    {
        return stilling = "fiskedirigent i havorkestra";
    }
    if (randomNumber == 1)
    {
        return stilling = "puddingkaster på bedriftskonferanser";
    }
    if (randomNumber == 2)
    {
        return stilling = "motedirektør for undertøy i country band musikkvideoer";
    }
    if (randomNumber == 3)
    {
        return stilling = "filkabinetts rådgiver for mellomstore bedrifter utenfor Hardangervidda";
    }
    if (randomNumber == 4)
    {
        return stilling = "analytiker for storting- og kjellerleilighets feng shui og måneenergiflyt";
    }
    else
    {
        return stilling = "?";
    }
}

 Console.WriteLine("\n");

}

