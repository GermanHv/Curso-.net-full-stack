// Variables
//int number = 15;
//number = 20;
float dec = 12.3f; // 7 digitos de presicion
double doce = 12.3433; // 15 digitos de presicion
bool food = false;
string name = "Alev";
char a = '1';

// var infiere el tipo de dato por su valor y no es posible modificarlos
var num = 15;
// num = "asd"; no es posible, solo se puede en js

//**********************************************
// Arrays: colección de valores de un mismo tipo
int[] numbers = new int[5]
{
    1,2,3,4,5 
};

//int[] numbers = new int[5];
//numbers[0] = 1;
//numbers[1] = 2;
//numbers[2] = 3;
//numbers[3] = 4;
//numbers[4] = 5;

//Console.WriteLine(numbers[5]);
//**********************************************
// Sentencias condicionales

var age = 12;
if (age > 60)
{
    Console.WriteLine("Es de la tercera edad");
}
else if(age > 18)
{
    Console.WriteLine("Es mayor de edad");
}
else
{
    Console.WriteLine("Es menor de edad");
}
//**********************************************
// Switch
switch (age)
{
    case < 18:
        Console.WriteLine("Es menor de edad");
        break;
    case < 60:
        Console.WriteLine("Es mayor de edad");
        break;
    default: Console.WriteLine("Es de la tercera edad");
        break;
}
//**********************************************
// Sentencias de iteración o repetición
var names = new string[4]
{
    "Germán","Alev","Day","hola"
};
//int i = 0;
//do
//{
//    Console.WriteLine(names[i]);
//    i = i + 1;
//} while (i < names.Length);


//while (i < names.Length)
//{
//    Console.WriteLine(names[i]);
//    i++;
//}

for (int i = 0; i<names.Length; i++)
{
    Console.WriteLine(names[i]); 
}
//**********************************************
// Funciones: Bloque de código


int square = SquareArea(30);
int SquareArea(int s)
{
    int result = s * s;
    return result;
}
Console.WriteLine(square);

//**********************************************
show("prueba de función");
bye();
//función que no retorna nada
void show (string message)
{
    Console.WriteLine(message); 
}
// función que no retorna nada y no recibe nada
void bye()
{
    show("adios");
}