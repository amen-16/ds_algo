using System;
class Program
{
    static void afficher(int[] t, int n)
    {
        foreach (int i in t)
        {
            Console.WriteLine(i);
        }
    }
    static int sommes(int[] t, int n)
    {
        int s = 0;
        for (int i = 0; i < n; i++)
        {
            s += t[i];
        }
        return s;
    }
    static double moyenne(int[] t, int n, int s)
    {
        double m = s / n;
        return m;
    }
    static int min(int[] t, int n)
    {
        int m = t[0];
        for (int i = 1; i < n; i++)
        {
            if (t[i] < m)
            {
                m = t[i];

            }

        }
        return m;

    }
    static int max(int[] t, int n)
    {
        int m = t[0];
        for (int i = 1; i < n; i++)
        {
            if (t[i] > m)
            {
                m = t[i];

            }

        }
        return m;

    }
    static bool recherche(int[] t, int n, int x)
    {
        int i = 0;
        bool f = false;
        while (i < n && f == false)
        {
            if (t[i] == x)
            {
                f = true;
            }
            i++;
        }
        return f;

    }
    static void remplir(int[] t, out int n)
    {

        n = 0;
        Console.WriteLine("donner la valeur" + (n + 1));
        int x = Convert.ToInt32(Console.ReadLine());
        while (x != -1)
        {
            Console.WriteLine("donner la valeur");


            t[n] = x;
            n++;
            x = Convert.ToInt32(Console.ReadLine());
        }
    }
    static int saisir()
    {
        Console.WriteLine("donne une valeur a rechercher ");
        int x = Convert.ToInt32(Console.ReadLine());
        return x;


    }

    static void Main()
    {
        int n;
        int[] t = new int[100];
        remplir(t, out n);
        int s = sommes(t, n);
        double m = moyenne(t, n, s);
        int mi = min(t, n);
        int ma = max(t, n);
        int x = saisir();
        bool f = recherche(t, n, x);
        Console.WriteLine("la resultat de la recherche est" + f);
        Console.WriteLine("la moyenne est" + String.Format("{0:F2}", m));
        Console.WriteLine("la moyenne est" + Math.Round(m));
        Console.WriteLine("la sommes est" + String.Format("{0:F2}", s));
        Console.WriteLine("la valeur minimale" + String.Format("{0:F2}", mi));
        Console.WriteLine("la valeur maximale est" + String.Format("{0:F2}", ma));



    }



}