using System;

public class Class1
{
	public Class1()
	{
        //1. Guardarlos en un arreglo.
        //2. Pedir al usuario que escriba un número a verificar.
        //3. Mostrar cuántas veces aparece ese número en el arreglo. 
        int[] numeros = new int[12];
        for(int i = 0; i<12;i++)
        { Console.WriteLine("Ingrese un numero");
            numeros[i] = Convert.ToInt32(ConsoleRead());
        }
        ConsoleWrite("Ingrese un numero a verificar");
        int verificar = Convert.ToInt32(ConsoleRead());
        int contar = 0;
        foreach (string verificar in numeros);
        {
            contar++;
            { ConsoleWrite("El numero" + verificar + "aparece" + contar + " veces"); }
        }
    }
}
