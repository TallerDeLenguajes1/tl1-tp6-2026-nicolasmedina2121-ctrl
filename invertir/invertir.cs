class Invertir
{
    public static void Main()
    {
        int numero;
        bool resultado;
        do{
            Console.WriteLine("Escriba un numero mayor a 0:");
            resultado = int.TryParse(Console.ReadLine(), out numero);
        }while(!resultado && numero > 0);
        int aux = 0;
        while(numero != 0){
            aux = aux + (numero % 10) * (int)Math.Pow(10,numero.ToString().Length - 1);
            numero = numero / 10;
        }
        Console.WriteLine($"Numero invertido: {aux}");
    }
}
