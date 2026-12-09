using PruebaPrimerProyectoConsola;

Console.WriteLine("Inicio de programa");
Class01Prueba.MensajePrueba(); //llamamos al metodo de la clase Class01Prueba
Console.WriteLine("Escribe tu nombre");
string nombre = Console.ReadLine();
string respuesta = Class01Prueba.MensajeBienvenida(nombre); //llamamos al metodo de la clase Class01Prueba
Console.WriteLine(respuesta); //mostramos la respuesta del metodo de la clase Class01Prueba
Console.WriteLine("Dame numero 1 ");
int num1 = int.Parse(Console.ReadLine());
Console.WriteLine("Dame numero 2 ");
int num2 = int.Parse(Console.ReadLine());
int suma = Class01Prueba.SumarNumeros(num1, num2); //llamamos al metodo de la clase Class01Prueba
Console.WriteLine("La suma de los numeros es: " + suma);



Console.WriteLine("Dame un dia en numero");
int dia = int.Parse(Console.ReadLine());
Console.WriteLine("Dame un mes en numero");
int mes = int.Parse(Console.ReadLine());
Console.WriteLine("Dame un anyo en numero");
int anyo = int.Parse(Console.ReadLine());
Console.WriteLine("El dia de la semana es: " + Class02DiaSemana.GetDiaSemana(dia, mes, anyo)); //llamamos al metodo de la clase Class02DiaSemana
//TENEMOS TIPOS DE DATOS Y TODOS SON CLASES
//UNA CLASE ESTÁ COMPUESTA POR PROPIEDADES Y MÉTODOS
//TENEMOS PROGRAMACION ORIENTADA A OBJETOS (POO)



int numero = 0;
string texto= "Hola miercoles";
//las conversiones son obligatorias
numero = Convert.ToInt32(texto); //Esto nos va a dar error por que no se puede convertir un texto a un numero
texto = Convert.ToString(numero); //esto si se puede convertir, un numero a un texto
float numeroDecimal = 4.5f;
numero = (int)numeroDecimal; //esto es un casteo, se puede hacer pero se pierde la parte decimal
if(numero >= 0)
{
    Console.WriteLine("El numero es positivo");
}
else if (numero <= 0)
{
    Console.WriteLine("El numero es negativo");
}
else
{
    Console.WriteLine("El numero es cero");
}

for(int x = 0; x >= 10; x++)
{
    Console.WriteLine("El valor de x es: " + x);
}

Console.WriteLine("Fin de programa");
