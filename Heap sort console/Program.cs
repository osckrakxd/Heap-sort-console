using System;
using System.Collections.Generic;

class GFG
{

    // Función 'heapify' (Acomodar el Montículo):
    // Su trabajo es asegurar que el nodo 'i' sea mayor que sus hijos.
    // Si no lo es, los intercambia y sigue revisando hacia abajo.
    static void heapify(List<int> arr, int n, int i)
    {

        // 1. Asumimos temporalmente que el nodo actual (i) es el más grande (el "jefe")
        int largest = i;

        // 2. Calculamos la posición de sus hijos en la lista (fórmulas de árbol binario)
        int l = 2 * i + 1; // Índice del hijo izquierdo
        int r = 2 * i + 2; // Índice del hijo derecho

        // 

        // 3. Comparamos con el hijo IZQUIERDO:
        // ¿Existe el hijo (l < n)? Y si existe, ¿es más grande que el "jefe" actual?
        if (l < n && arr[l] > arr[largest])
            largest = l; // Si gana el hijo, él es el nuevo "jefe" temporal

        // 4. Comparamos con el hijo DERECHO:
        // ¿Existe el hijo (r < n)? Y si existe, ¿es más grande que el que va ganando?
        if (r < n && arr[r] > arr[largest])
            largest = r; // Si gana el derecho, actualizamos el "jefe"

        // 5. Si el "jefe" (largest) YA NO es el nodo original (i), hubo un cambio
        if (largest != i)
        {
            // Hacemos el intercambio (swap) para poner al más grande arriba
            int temp = arr[i];
            arr[i] = arr[largest];
            arr[largest] = temp;

            // RECURSIVIDAD:
            // Como movimos cosas, el sub-árbol de abajo pudo haber quedado desordenado.
            // Llamamos a heapify otra vez en el nodo afectado para arreglarlo hacia abajo.
            heapify(arr, n, largest);
        }
    }

    // Función principal que dirige el ordenamiento
    static void heapSort(List<int> arr)
    {
        int n = arr.Count;

        // PASO 1: Construir el Heap Inicial (Transformar la lista en un Max-Heap)
        // Empezamos desde la mitad del arreglo hacia atrás (los últimos nodos son hojas y no necesitan revisarse).
        // Al terminar este ciclo, el número más grande de todos estará seguro en la posición 0.
        for (int i = n / 2 - 1; i >= 0; i--)
            heapify(arr, n, i);

        // PASO 2: Extraer elementos uno por uno
        // El bucle va desde el final hacia el principio
        for (int i = n - 1; i > 0; i--)
        {

            // A. Movemos la raíz actual (que es el máximo valor actual) al final de la lista.
            // Esto "guarda" el número más grande en su posición final ordenada.
            int temp = arr[0];
            arr[0] = arr[i];
            arr[i] = temp;

            // B. Llamamos a heapify en el montículo REDUCIDO.
            // Pasamos 'i' como tamaño porque ya no queremos tocar los elementos ordenados del final.
            // Esto vuelve a poner el siguiente número más grande en la posición 0.
            heapify(arr, i, 0);
        }
    }

    // 

    static void Main()
    {
        // Lista desordenada inicial
        List<int> arr = new List<int> { 9, 4, 3, 8, 10, 2, 5 };

        // Llamamos a la función de ordenamiento
        heapSort(arr);

        // Imprimimos el resultado final
        Console.WriteLine("Lista ordenada:");
        foreach (int x in arr)
            Console.Write(x + " ");
        Console.ReadKey(); 
    }
}