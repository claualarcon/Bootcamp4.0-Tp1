/*
    * Bootcamp 4.0 Resolucion Guia de ejercicios Clase 1 y 2 
    * Tipos, Conversiones, Operadores y Control de flujo
    * Desarrollado por Claudia Alarcon
    * Fecha: Octubre 2025 
*/
using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("          Menu: Guia de ejercicios        ");
            Console.WriteLine("==========================================");
            Console.WriteLine("1. Ejercicio 1");
            Console.WriteLine("2. Ejercicio 2");
            Console.WriteLine("3. Ejercicio 3");
            Console.WriteLine("4. Ejercicio 4");
            Console.WriteLine("5. Ejercicio 5");
            Console.WriteLine("6. Ejercicio 6");
            Console.WriteLine("7. Ejercicio 7");
            Console.WriteLine("8. Ejercicio 8");
            Console.WriteLine("9. Ejercicio 9");
            Console.WriteLine("10. Ejercicio 10");
            Console.WriteLine("11. Ejercicio 11");
            Console.WriteLine("12. Ejercicio 12");
            Console.WriteLine("13. Ejercicio 13");
            Console.WriteLine("14. Ejercicio 14");
            Console.WriteLine("15. Ejercicio 15");
            Console.WriteLine("16. Ejercicio 16");
            Console.WriteLine("17. Ejercicio 17");
            Console.WriteLine("18. Ejercicio 18");
            Console.WriteLine("19. Ejercicio 19");
            Console.WriteLine("20. Ejercicio 20");
            Console.WriteLine("21. Ejercicio 21");
            Console.WriteLine("0. Salir");
            Console.WriteLine("==========================================");
            Console.Write("Seleccione una opcion: ");

            // Validar entrada
            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Debe ingresar un número válido.");
                Console.ReadKey();
                continue;
            }

            Console.Clear();

            switch (opcion)
            {
                case 1:
                    Ejercicio1();
                    break;
                case 2:
                    Ejercicio2();
                    break;
                case 3:
                    Ejercicio3();
                    break;
                case 4:
                    Ejercicio4();
                    break;
                case 5:
                    Ejercicio5();
                    break;
                case 6:
                    Ejercicio6();
                    break;
                case 7:
                    Ejercicio7();
                    break;
                case 8:
                    Ejercicio8();
                    break;
                case 9:
                    Ejercicio9();
                    break;
                case 10:
                    Ejercicio10();
                    break;
                case 11:
                    Ejercicio11();
                    break;
                case 12:
                    Ejercicio12();
                    break;
                case 13:
                    Ejercicio13();
                    break;
                case 14:
                    Ejercicio14();
                    break;
                case 15:
                    Ejercicio15();
                    break;
                case 16:
                    Ejercicio16();
                    break;
                case 17:
                    Ejercicio17();
                    break;
                case 18:
                    Ejercicio18();
                    break;
                case 19:
                    Ejercicio19();
                    break;
                case 20:
                    Ejercicio20();
                    break;
                case 21:
                    Ejercicio21();
                    break;
                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione una tecla para volver al menú...");
                Console.ReadKey();
            }
        }
        while (opcion != 0);
    }

     //---------------------------------//
    //  Desarrollo de los ejercicios   //
   //---------------------------------//

    static void Ejercicio1()
    {
        //Ejercicio 1: Numero positivo o negativo
        Console.WriteLine("Ejercicio 1");
        Console.WriteLine("Ingrese un numero positivo o negativo:  ");
        int numero = int.Parse(Console.ReadLine()!);
        if (numero > 0)
        {
            Console.WriteLine("El numero es positivo");
        }
        else if (numero < 0)
        {
            Console.WriteLine("El numero es negativo");
        }
        else
        {
            Console.WriteLine("El numero es cero");
        }
    }

    static void Ejercicio2()
    {
        //Ejercicio 2: Comparacion de tres numeros
        Console.WriteLine("Ejercicio 2");
        Console.WriteLine("Ingrese primer numero:  ");
        int numero1 = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Ingrese segundo numero:  ");
        int numero2 = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Ingrese tercer numero:  ");
        int numero3 = int.Parse(Console.ReadLine()!);
        if (numero1 > numero2 && numero1 > numero3)
        {
            Console.WriteLine("El primer numero es el mayor: " + numero1);
        }
        else if (numero2 > numero1 && numero2 > numero3)
        {
            Console.WriteLine("El segundo numero es el mayor: " + numero2);
        }
        else if (numero3 > numero1 && numero3 > numero2)
        {
            Console.WriteLine("El tercer numero es el mayor: " + numero3);
        }
        else
        {
            Console.WriteLine("Hay numeros iguales entre si");
        }
    }

    static void Ejercicio3() {

        //Ejercicio 3: Multiplo
        Console.WriteLine("Ejercicio 3");
        Console.WriteLine("Ingrese un numero:  ");
        int numeroMultiplo = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Ingrese otro numero:  ");
        int numeroDivisor = int.Parse(Console.ReadLine()!);
        if (numeroMultiplo % numeroDivisor == 0)
        {
            Console.WriteLine("El numero " + numeroMultiplo + " es multiplo de " + numeroDivisor);
        }
        else
        {
            Console.WriteLine("El numero " + numeroMultiplo + " no es multiplo de " + numeroDivisor);
        }

    }

    static void Ejercicio4() {
        //Ejercicio 4: Descuento en tienda
        Console.WriteLine("Ejercicio 4");
        Console.WriteLine("Ingrese precio del producto:  ");
        int precio = int.Parse(Console.ReadLine()!);
        if (precio > 1000) 
        {
            decimal precioDescuento = precio - ((precio * 10) / 100);
            Console.WriteLine("Precio con descuento del 10 % es: $" + precioDescuento);

        } 
        else 
        { 
            Console.WriteLine("Precio sin descuento: $" + precio);
        }
    }

    static void Ejercicio5() {
        //Ejercicio 5: Conversion de tipo
        Console.WriteLine("Ejercicio 5");
        Console.WriteLine("Ingrese un numero decimal: ");

        //Lee numero decimal desde la consola
        double numeroDecimal = double.Parse(Console.ReadLine() !);

        //Conversion explicita a entero (CAST)
        
        int numeroEntero = (int)numeroDecimal;

        //Muestro ambos valores
        Console.WriteLine($"\nNumero decimal: {numeroDecimal}");
        Console.WriteLine($"Numero entero: {numeroEntero}");

        //Explicacion: 
        Console.WriteLine("Al convertir un numero decimal a entero, se pierde la parte decimal (los numeros despues de la coma) no redondea, solo trunca");

    }

    static void Ejercicio6() {
        //Ejercicio 6: Clasificacion por edad 
        Console.WriteLine("Ejercicio 6");
        Console.WriteLine("Ingrese su edad:  ");
        int edad = int.Parse(Console.ReadLine()!);

        if(edad < 0)
        {
            Console.WriteLine("Edad no valida");
        }
        else if (edad <= 12)
        {
            Console.WriteLine("Es Nino");
        }
        else if (edad <= 19)
        {
            Console.WriteLine("Es Adolescente");
        }
        else if (edad <= 59)
        {
            Console.WriteLine("Es Adulto");
        }
        else
        {
            Console.WriteLine("Es Adulto mayor");
        }   
    }
    static void Ejercicio7() {
        //Ejercicio 7: Numero dentro del rango 1 - 100

        Console.WriteLine("Ingrese un numero: ");
        int numero = int.Parse(Console.ReadLine() !);

        if (numero >= 1 && numero <= 1000){ 
            Console.WriteLine("El numero se encuentra dentro del rango");

        }
        else
        {
            Console.WriteLine("Numero fuera del rango");
        }
    }    
    
    static void Ejercicio8() {
        //Ejercicio 8 : Par o impar con operador ternario
        Console.WriteLine("Ejercicio 8");
        Console.WriteLine("Ingrese un numero:  ");
        int numero = int.Parse(Console.ReadLine()!);
        
        string resultado = (numero % 2 == 0) ? "El numero es par" : "El numero es impar";
        Console.WriteLine(resultado);
    }
    static void Ejercicio9() {
        //Ejercicio 9 Calculo de impuestos
        Console.WriteLine("Ejercicio 9");
        Console.WriteLine("Ingrese su Ingreso anual:  ");
        double ingresoAnual = double.Parse(Console.ReadLine()!);
        double impuesto = 0;
        if (ingresoAnual < 10000)
        {
            impuesto = 0;
        }
        else if (ingresoAnual <= 50000) 
        {
            impuesto = ingresoAnual * 0.10; // 10%
        }
        else // mayor a 50000
        {
            impuesto = ingresoAnual * 0.20; // 20%
        }

        Console.WriteLine("El impuesto a pagar es: $" + impuesto);

    }
    static void Ejercicio10() { 
        //Ejercicio 10: Dia de la semana con switch
        Console.WriteLine("Ejercicio 10");
        Console.WriteLine("Ingrese un numero del 1 al 7:  ");
        int dia = int.Parse(Console.ReadLine()!);
        switch (dia)
        {
            case 1:
                Console.WriteLine("Lunes");
                break;
            case 2:
                Console.WriteLine("Martes");
                break;
            case 3:
                Console.WriteLine("Miercoles");
                break;
            case 4:
                Console.WriteLine("Jueves");
                break;
            case 5:
                Console.WriteLine("Viernes");
                break;
            case 6:
                Console.WriteLine("Sabado");
                break;
            case 7:
                Console.WriteLine("Domingo");
                break;
            default:
                Console.WriteLine("Numero invalido");
                break;
        }
    }
    static void Ejercicio11() {
        //Menu con switch
        Console.WriteLine("Ejercicio 11");
        Console.WriteLine("Ingrese el primer numero:  ");
        double numero1 = double.Parse(Console.ReadLine()!);
        Console.WriteLine("Ingrese el segundo numero:  ");
        double numero2 = double.Parse(Console.ReadLine()!);
        Console.WriteLine("Seleccione la operacion a realizar: ");
        Console.WriteLine("1. Suma");
        Console.WriteLine("2. Resta");
        Console.WriteLine("3. Multiplicacion");
        Console.WriteLine("4. Division");
        int operacion = int.Parse(Console.ReadLine()!);
        double resultado = 0;
        switch (operacion)
        {
            case 1:
                resultado = numero1 + numero2;
                Console.WriteLine("El resultado de la suma es: " + resultado);
                break;
            case 2:
                resultado = numero1 - numero2;
                Console.WriteLine("El resultado de la resta es: " + resultado);
                break;
            case 3:
                resultado = numero1 * numero2;
                Console.WriteLine("El resultado de la multiplicacion es: " + resultado);
                break;
            case 4:
                if (numero2 != 0)
                {
                    resultado = numero1 / numero2;
                    Console.WriteLine("El resultado de la division es: " + resultado);
                }
                else
                {
                    Console.WriteLine("Error: No se puede dividir por cero.");
                }
                break;
            default:
                Console.WriteLine("Operacion no valida");
                break;
        }
    }
    static void Ejercicio12() { 
        //Ejercicio 12: Contador de pares.
        Console.WriteLine("Ejercicio 12");
        Console.WriteLine("Ingrese un numero N:  ");
        int N = int.Parse(Console.ReadLine()!);
        int contadorPares = 0;
        for (int i = 1; i <= N; i++)
        {
            if (i % 2 == 0)
            {
                contadorPares++;
            }
        }
        Console.WriteLine("Cantidad de numeros pares entre 1 y " + N + " es: " + contadorPares);

    }   
    static void Ejercicio13() {
        //Ejercicio 13: SUma de numeros impares.
        Console.WriteLine("Ejercicio 13");
        int sumaImpares = 0;
        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 != 0)
            {
                sumaImpares += i;
            }
        }
        Console.WriteLine("La suma de los numeros impares del 1 al 100 es: " + sumaImpares);
    }
    static void Ejercicio14() {
        //Ejercicio 14: Contador de letras .

        Console.WriteLine("Ejercicio 14");
        Console.WriteLine("Ingrese una palabra:  ");
        string palabra = Console.ReadLine()!;
        int cantidadLetras = palabra.Length;
        Console.WriteLine("La palabra " + palabra + " tiene " + cantidadLetras + " letras.");

    }
    static void Ejercicio15() {
        //Ejercicio 15: Tabla de multiplicar.
        Console.WriteLine("Ejercicio 15");
        Console.WriteLine("Ingrese un numero para mostrar su tabla de multiplicar:  ");
        int numero = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Tabla de multiplicar del " + numero + ":");
        for (int i = 1; i <= 10; i++)
        {
            int resultado = numero * i;
            Console.WriteLine(numero + " x " + i + " = " + resultado);
        }
        
    }
    static void Ejercicio16() { 
       // Ejercicio1 16: Promedio de Notas.

        Console.WriteLine("Ejercicio 16");
        double sumaNotas = 0;
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Ingrese la nota " + i + ":  ");
            double nota = double.Parse(Console.ReadLine()!);
            sumaNotas += nota;
        }
        double promedio = sumaNotas / 5;
        Console.WriteLine("El promedio de las notas es: " + promedio);
        if (promedio >= 6)
        {
            Console.WriteLine("El estudiante aprueba.");
        }
        else
        {
            Console.WriteLine("El estudiante no aprueba.");
        }   

    }
    static void Ejercicio17() { 
        //Ejercicio 17: Contador hasta que sea cero.

        Console.WriteLine("Ejercicio 17");
        double sNumeros = 0;
        int contadorNumeros = 0;

        while (true)
        {
            Console.WriteLine("Ingrese un numero entero (0 para terminar):  ");
            int numero = int.Parse(Console.ReadLine()!);
            if (numero == 0)
            {
                break;
            }
            sNumeros += numero;
            contadorNumeros++;
        }
        Console.WriteLine("Cantidad de numeros introducidos: " + contadorNumeros);


    }
    static void Ejercicio18() {
        //Ejercicio 18: Suma acumulada con condición.
        Console.WriteLine("Ejercicio 18");
        double sNumeros = 0;
        int contadorNumeros = 0;

        while (sNumeros <= 100)
        {
            Console.WriteLine("Ingrese un numero:  ");
            double numero = double.Parse(Console.ReadLine()!);
            sNumeros += numero;
            contadorNumeros++;
        }
        Console.WriteLine("Cantidad de numeros introducidos hasta superar 100: " + contadorNumeros);

    }
    static void Ejercicio19() {
        //Ejercicio 19: Contador de dígitos.
        Console.WriteLine("Ejercicio 19");
        Console.WriteLine("Ingrese un numero entero:  ");
        string numText = Console.ReadLine()!;
        int numero = int.Parse(numText);

        if (numero < 0)
        {
            numText = numText.Substring(1);
        }

        int cantidadDigitos = numText.Length;

        Console.WriteLine($"\nEl numero {numero} tiene {cantidadDigitos} digito.");

    }
    static void Ejercicio20() {
        //Ejercicio 20: Contar Vocales. Pedir una palabra y contar cuantas vocales tiene.

        Console.WriteLine("Ejercicio 20");
        Console.WriteLine("Ingrese una palabra: ");
        string palabra = Console.ReadLine()!.ToLower(); //la palabra ingresada lo paso a minuscula

        int contador = 0;
        foreach (char letra in palabra) {
            if (letra =='a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u') {
                contador++;
            }
        }

        Console.WriteLine($"\nLa palabra \"{palabra}\" tiene {contador} vocales. ");


    }


    static void Ejercicio21() { 
        //Ejercicio 21: Mini Cajero Automatico.
        Console.WriteLine("Ejercicio 21");
        double saldo = 1000; //Saldo inicial
        int opcion;

        do
        {
            Console.WriteLine("\n--- Mini Cajero Automatico ---");
            Console.WriteLine("1. Consultar Saldo");
            Console.WriteLine("2. Depositar Dinero");
            Console.WriteLine("3. Retirar Dinero");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");

            string entrada = Console.ReadLine()!;

            if(!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Debe ingresar un número válido.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Su saldo actual es: ${saldo}");
                    break;
                case 2:
                    Console.Write("Ingrese el monto a depositar: $");

                    if (double.TryParse(Console.ReadLine(), out double deposito) && deposito > 0)
                    {
                        saldo += deposito;
                        Console.WriteLine($"Deposito exitoso. Nuevo saldo: ${saldo}");
                    }
                    else
                    {
                        Console.WriteLine("Monto de deposito debe ser positivo.");
                    }
                    break;
                case 3:
                    Console.Write("Ingrese el monto a retirar: $");
                    double retiro = double.Parse(Console.ReadLine()!);
                    if (retiro <= 0)
                    {
                        Console.WriteLine("Monto de retiro debe ser positivo.");
                        break;
                    }
                    if (retiro <= saldo)
                    {
                        saldo -= retiro;
                        Console.WriteLine($"Retiro exitoso. Nuevo saldo: ${saldo}");
                    }
                    else
                    {
                        Console.WriteLine("Saldo insuficiente para realizar el retiro.");
                    }
                    break;
                case 0:
                    Console.WriteLine("Gracias por usar el cajero automatico.");
                    break;
                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }
        } while (opcion != 0);

    }
}




