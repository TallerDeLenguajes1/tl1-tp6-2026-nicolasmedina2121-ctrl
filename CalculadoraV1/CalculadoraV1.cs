namespace CalculadoraV1;

class CalculadoraV1
{
    public static void Main()
    {
        int eleccion, operacion = 0;
        bool resultado;
        char repetir;
        do{
            Console.WriteLine("----Calculadora----");
            Console.WriteLine("\n1: Suma\n\n2: Resta\n\n3: Multiplicacion\n\n 4: Division");
            do{
                Console.WriteLine("\n\nElija una opcion (1,2,3,4):");
                resultado = int.TryParse(Console.ReadLine(), out eleccion);
            }while(!resultado || eleccion < 1 || eleccion > 4);
            Console.WriteLine("Numero 1:");
            int.TryParse(Console.ReadLine(), out int numero1);
            Console.WriteLine("Numero 2:");
            int.TryParse(Console.ReadLine(), out int numero2);
            switch (eleccion)
            {
                case 1: operacion = numero1 + numero2;
                        break;
                case 2: operacion = numero1 - numero2;
                        break;
                case 3: operacion = numero1 * numero2;
                        break;
                case 4: operacion = numero1 / numero2;
                        break;                        
            }
            Console.WriteLine($"El resultado de la operacion es: {operacion}");
            Console.WriteLine("Desea realizar otra operacion[Y/N]?:");
        }while(repetir == 'Y');
    }
}
 