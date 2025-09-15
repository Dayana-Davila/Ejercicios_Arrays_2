using System;

public class Class1
{
	public Class1()
	{
        //1. Solicitar al usuario que ingrese 6 números.
        //2. Guardarlos en un arreglo original.
        //3. Crear un segundo arreglo y copiar los valores del primero.
        //4. Mostrar ambos arreglos en pantalla. 
        int[] numeros = new int[6];
        int[] copia = new int[6];
        for (int i =0; i<6; i++)
        { ConsoleWirteLine("Ingrese un numero");
            numeros[i] = Convert.ToInt32(ConsoleRaed());
            copia[i] = numeros[i];
        }
     ConsoleWrite("El arreglo original es" + numeros + "y el arreglo copia es" + copia);
    }
}
