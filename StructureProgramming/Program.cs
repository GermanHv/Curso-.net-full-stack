int limit  = 5;
var beers = new String[limit];
int iBeers = 0;
int option = 0;

do
{
    Console.Clear();
    ShowMenu();
    option = int.Parse(Console.ReadLine());

    switch (option)
    {
        case 1:
            if (iBeers < limit)
            {
                Console.Clear();
                Console.WriteLine("Escribe un nombre de cerveza: ");
                var beer = Console.ReadLine();
                beers[iBeers] = beer;
                iBeers++;
            }
            else
            {
                Console.WriteLine("Ya no caben cervezas");
            }
                break;

        case 2:
            ShowBeers(beers, iBeers);
            break;

        case 3:
            Console.WriteLine("Adios :)");
            break;

        default:
            Console.WriteLine("Opción no válida");
            break;
    }

} while (option != 3);

void ShowMenu()
{
    Console.WriteLine("1. Agregar nombre");
    Console.WriteLine("2. Mostrar nombres");
    Console.WriteLine("3. Salir");
}

void ShowBeers(string[] beers, int iBeers)
{
    Console.Clear();
    Console.WriteLine("-------Cervezas-------");
    for (int i = 0; i< iBeers; i++)
    {
        Console.WriteLine(beers[i]);
    }
    Console.WriteLine("Presona una tecla para continuar");
    Console.ReadLine();
}