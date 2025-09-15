using System;

public class Class1
{
	public Class1()
	{
        //1. Solicitar al usuario que ingrese 10 números enteros.
        //2. Guardarlos en un arreglo.
        //3. Calcular y mostrar la suma de todos los números pares ingresados. 
        int[] numeros = new int[10];
        int Sumar = 0;
        for (int i = 0; i < 10; i++)
        {
            console.WriteLine("Ingrese un numero");
            numeros[i] = Convert.ToInt32(ConsoleRead());
            if (numeros[i] % 2 ==0)
            {Sumar += numeros[i];}
        }
        consoleWrite("Los numeros enteros son" + numeros "y la suma de los numeros pares son" + Sumar);

    }
}
