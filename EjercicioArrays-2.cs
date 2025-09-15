using System;

public class Class1
{
    public Class1()
    {
        //1. Almacenar los nombres en un arreglo de cadenas.
        //2. Recorrer cada nombre y contar cuántas vocales tiene en total.
        //3. Mostrar en pantalla el resultado. 
        string[] nombres = new string[5];
        int contarVocales = 0;
        for (int i = 0; i < 5; i++)
        { consoleWrite("Ingrese un nombre");
            nombres[i] = ConsoleReadLine());
        foreach (char c in nombres[int])
        if ("aeiouAEIOU".Contains(c))
        { contarVocales++; }
        Console.WriteLine("El total de vocales es" + contarVocales); 
    }
}
