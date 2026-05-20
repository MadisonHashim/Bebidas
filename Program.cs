namespace Simulador_cafeteria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            string tamaño;
            float precio;

            //Bebida 1
            Console.WriteLine("Ingrese el nombre de la bebida 1:");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño:");
            tamaño = Console.ReadLine();

            Console.WriteLine("Ingrese el precio:");
            precio = float.Parse(Console.ReadLine());

            Bebida bebida1 = new Bebida(nombre, tamaño, precio);

            //Bebida 2
            Console.WriteLine("\nIngrese el nombre de la bebida 2:");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño:");
            tamaño = Console.ReadLine();

            Console.WriteLine("Ingrese el precio:");
            precio = float.Parse(Console.ReadLine());

            Bebida bebida2 = new Bebida(nombre, tamaño, precio);

            //Bebida 3
            Console.WriteLine("\nIngrese el nombre de la bebida 3:");
            nombre = Console.ReadLine();

            Console.WriteLine("Ingrese el tamaño:");
            tamaño = Console.ReadLine();

            Console.WriteLine("Ingrese el precio:");
            precio = float.Parse(Console.ReadLine());

            Bebida bebida3 = new Bebida(nombre, tamaño, precio);

            //Aplicar descuento a la bebida 1
            bebida1.AplicarDescuento(10);

            //Mostrar preparación
            Console.WriteLine("\nPREPARANDO BEBIDAS");

            Console.WriteLine(bebida1.Preparar());
            Console.WriteLine(bebida2.Preparar());
            Console.WriteLine(bebida3.Preparar());

            //Mostrar descripciones
            Console.WriteLine("\nDESCRIPCIÓN DE BEBIDAS");

            Console.WriteLine(bebida1.MostrarDescripcion());
            Console.WriteLine(bebida2.MostrarDescripcion());
            Console.WriteLine(bebida3.MostrarDescripcion());

            Console.ReadKey();
        }
    }
}
