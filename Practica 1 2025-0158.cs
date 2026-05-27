

using System;//El usinng System: sirve para permitir usar las funciones basicas de C# 

double num1, num2;//Aqui cree dos variables,num1 y num2 ,Se usa double porque permite almacenar números con decimales

Console.Write("Ingrese el primer número: ");//Console.Write() escribe sin hacer salto de línea
num1 = Convert.ToDouble(Console.ReadLine());//Console.ReadLine():Lee lo que escribe el usuario/ Convert.ToDouble(): Convierte el texto ingresado a un número decimal double


Console.Write("Ingrese el segundo número: ");
num2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Suma: " + (num1 + num2));//num1 + num2  se realiza la suma// Console.WriteLine() muestra el resultado.
Console.WriteLine("Resta: " + (num1 - num2));
Console.WriteLine("Multiplicación: " + (num1 * num2));
Console.WriteLine("División: " + (num1 / num2));

Console.WriteLine("Raíz cuadrada del primer número: " + Math.Sqrt(num1));// Math.Sqrt() calcula la raíz cuadrada,num1 es el número al que se le calcula la raíz
Console.WriteLine("Raíz cuadrada del segundo número: " + Math.Sqrt(num2));