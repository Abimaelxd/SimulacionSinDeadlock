using System;
using System.Threading;

class Program
{
    /*
     Simulación en C# SIN Deadlock

     Este programa demuestra cómo se puede evitar un interbloqueo (deadlock),
     asegurando que todos los procesos adquieran los recursos compartidos 
     en el mismo orden. 

     A diferencia del caso con deadlock, aquí Proceso1 y Proceso2 bloquean
     primero RecursoA y luego RecursoB, evitando que queden esperando 
     indefinidamente. Esto permite que ambos procesos finalicen correctamente.
    */

    static object RecursoA = new object();   // Recurso compartido A
    static object RecursoB = new object();   // Recurso compartido B

    static void Proceso1()
    {
        lock (RecursoA)
        {
            Console.WriteLine("{0}", "Proceso 1: Bloqueó Recurso A".PadLeft((Console.WindowWidth + "Proceso 1: Bloqueó Recurso A".Length) / 2));
            Thread.Sleep(100);
            lock (RecursoB)
            {
                Console.WriteLine("{0}", "Proceso 1: Bloqueó Recurso B".PadLeft((Console.WindowWidth + "Proceso 1: Bloqueó Recurso B".Length) / 2));
            }
        }
    }

    static void Proceso2()
    {
        lock (RecursoA)
        {
            Console.WriteLine("{0}", "Proceso 2: Bloqueó Recurso A".PadLeft((Console.WindowWidth + "Proceso 2: Bloqueó Recurso A".Length) / 2));
            Thread.Sleep(100);
            lock (RecursoB)
            {
                Console.WriteLine("{0}", "Proceso 2: Bloqueó Recurso B".PadLeft((Console.WindowWidth + "Proceso 2: Bloqueó Recurso B".Length) / 2));
            }
        }
    }

    static void Main()
    {
        // Mensajes iniciales antes de iniciar los hilos
        Console.WriteLine("{0}", "Simulación SIN deadlock iniciada.".PadLeft((Console.WindowWidth + "Simulación SIN deadlock iniciada.".Length) / 2));
        Console.WriteLine();
        Console.WriteLine("{0}", "Programa terminará automáticamente al finalizar ambos procesos.".PadLeft((Console.WindowWidth + "Programa terminará automáticamente al finalizar ambos procesos.".Length) / 2));

        Thread t1 = new Thread(Proceso1);
        Thread t2 = new Thread(Proceso2);

        t1.Start();
        t2.Start();

        // Espera que ambos procesos finalicen
        t1.Join();
        t2.Join();

        // Mensaje final
        Console.WriteLine();
        Console.WriteLine("{0}", "Programa finalizado correctamente sin deadlock.".PadLeft((Console.WindowWidth + "Programa finalizado correctamente sin deadlock.".Length) / 2));
    }
}
