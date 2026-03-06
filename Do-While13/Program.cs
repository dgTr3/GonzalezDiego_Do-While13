Console.WriteLine("Contar números hasta qeu ingrese el 0");
int contador = 0;
int numero;
do
{
    Console.WriteLine("Ingrese un número");
    numero=int.Parse(Console.ReadLine());
    if (numero != 0)
        contador++;
} while (numero != 0);
Console.WriteLine("Numero ingresados: " +contador);