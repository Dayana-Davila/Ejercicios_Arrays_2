using System;

public class Class1
{
	public Class1()
	{
        //1. Guardar las calificaciones en un arreglo.
        //2. Ordenar el arreglo de menor a mayor.
        //3. Mostrar las calificaciones ordenadas. 
        int[] calificaciones = new int[7];
        for (int i=0; i <7; i++)
        { consoleWrite("Ingrese una calificación");
            calificaciones[i] = Convert.ToInt32(ConsoleRead());
            Array.Sort(califiaciones);
            ConsoleWirte("Las caliifcaciones ordenadas son" + calificaciones);
        }
    }
}
