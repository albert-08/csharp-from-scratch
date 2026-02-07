Saludar();

void Saludar()
{
    Console.WriteLine("Hola Mundo");
}

SaludarPersona("Juan");
SaludarPersona("María");

void SaludarPersona(string nombre)
{
    Console.WriteLine($"Hola {nombre}");
}

MostrarInfo("Ana", 25);

void MostrarInfo(string nombre, int edad)
{
    Console.WriteLine($"Nombre: {nombre}, Edad: {edad}");
}

int suma = Sumar(5, 10);
Console.WriteLine($"La suma es: {suma}");

int Sumar(int a, int b)
{
    return a + b;
}

bool esPar = EsPar(4);
Console.WriteLine($"¿El número es par? {esPar}");

bool EsPar(int numero)
{
    return numero % 2 == 0;
}

int[] numeros = [10, 20, 30, 40, 50];
string[] frutas = ["Manzana", "Banana", "Cereza", "Uva"];

Console.WriteLine("Primer número: " + numeros[0]);
Console.WriteLine("Segunda fruta: " + frutas[1]);

string[] paises = ["Argentina", "Brasil", "Chile", "Colombia"];

for (int i = 0; i < paises.Length; i++)
{
    Console.WriteLine($"País {i + 1}: {paises[i]}");
}

List<string> nombres = ["Ana", "Luis", "Carlos", "Marta"];
nombres.Add("Sofía");
nombres.Add("Diego");
Console.WriteLine($"Lista después de Add: {string.Join(", ", nombres)}");

nombres.Insert(1, "Elena");
Console.WriteLine($"Lista después de Insert: {string.Join(", ", nombres)}");

nombres.Remove("Carlos");
Console.WriteLine($"Lista después de Remove: {string.Join(", ", nombres)}");

List<int> nums = [3, 1, 4, 1, 5, 9, 2, 6, 5];

nums.Sort();
Console.WriteLine($"Lista ordenada: {string.Join(", ", nums)}");