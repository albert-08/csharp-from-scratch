// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

int edad = 31;

if (edad >= 18)
{
    Console.WriteLine($"Edad: {edad}: Mayor de edad\n");
}

int temperatura = 25;
if (temperatura > 30)
{
    Console.WriteLine("Hace calor\n");
}
else
{
    Console.WriteLine($"Temperatura agradable: {temperatura}°C, No hace calor\n");
}

int numero = 10;
string tipo = numero % 2 == 0 ? "par" : "impar";
Console.WriteLine($"El número {numero} es {tipo}\n");

int dia = 3;
switch (dia)
{
    case 1:
        Console.WriteLine("Lunes");
        break;
    case 2:
        Console.WriteLine("Martes");
        break;
    case 3:
        Console.WriteLine("Miércoles");
        break;
    case 4:
        Console.WriteLine("Jueves");
        break;
    case 5:
        Console.WriteLine("Viernes");
        break;
    case 6:
        Console.WriteLine("Sábado");
        break;
    case 7:
        Console.WriteLine("Domingo");
        break;
    default:
        Console.WriteLine("Día no válido");
        break;
}

string mes = "Enero";
int dias = mes switch
{
    "Enero" or "Marzo" or "Mayo" or "Julio" or "Agosto" or "Octubre" or "Diciembre" => 31,
    "Febrero" => 28,
    "Abril" or "Junio" or "Septiembre" or "Noviembre" => 30,
    _=> 0
};

Console.WriteLine($"El mes de {mes} tiene {dias} días\n");

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine($"Número: {i}");
}

// Agregar un ejemplo de uso de While
int contador = 1;
while (contador <= 5)
{
    Console.WriteLine($"Contador: {contador}");
    contador++;
}

// Agregar un ejemplo de uso de Do-While
int numeroDoWhile = 10;
do
{
    Console.WriteLine($"Número Do-While: {numeroDoWhile}");
    numeroDoWhile++;
} while (numeroDoWhile <= 5);

// Agregar un ejemplo de uso de foreach
string[] frutas = { "Manzana", "Banana", "Cereza" };
foreach (string fruta in frutas)
{
    Console.WriteLine($"Fruta: {fruta}");
}

int[] numeros = [10, 20, 30, 40, 50];
int suma = 0;

foreach (var num in numeros)
{
    suma += num;
    Console.WriteLine($"Número actual: {num}, Suma acumulada: {suma}");
}