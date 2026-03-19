int edad;
Console.WriteLine("ingrese su edad:");
if(int.TryParse(Console.ReadLine(), out edad))
{
    if(edad >0&&edad<125)
    {
        Console.WriteLine("edad valida");

    }
    else
    {
        Console.WriteLine("edad invalida ");
    }
}
