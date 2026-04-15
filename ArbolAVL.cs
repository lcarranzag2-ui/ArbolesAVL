using System;

namespace ArbolesAVL
{
   
    class Nodo
    {
        public int Valor;
        public int Altura;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int valor)
        {
            Valor = valor;
            Altura = 1; 
        }
    }

    class ArbolAVL
    {
        private Nodo raiz;

                private int ObtenerAltura(Nodo nodo)
        {
            return nodo == null ? 0 : nodo.Altura;
        }

       
        private int ObtenerBalance(Nodo nodo)
        {
            return nodo == null ? 0 : ObtenerAltura(nodo.Izquierdo) - ObtenerAltura(nodo.Derecho);
        }

      
        private void ActualizarAltura(Nodo nodo)
        {
            nodo.Altura = 1 + Math.Max(ObtenerAltura(nodo.Izquierdo), ObtenerAltura(nodo.Derecho));
        }

      
        private Nodo RotarDerecha(Nodo y)
        {
            Nodo x = y.Izquierdo;
            Nodo T2 = x.Derecho;

            
            x.Derecho = y;
            y.Izquierdo = T2;

            
            ActualizarAltura(y);
            ActualizarAltura(x);

            return x; 
        }
        private Nodo RotarIzquierda(Nodo x)
        {
            Nodo y = x.Derecho;
            Nodo T2 = y.Izquierdo;

           
            y.Izquierdo = x;
            x.Derecho = T2;

            
            ActualizarAltura(x);
            ActualizarAltura(y);

            return y; 
        }

        
        public void Insertar(int valor)
        {
            raiz = InsertarRecursivo(raiz, valor);
        }

        private Nodo InsertarRecursivo(Nodo nodo, int valor)
        {
         
            if (nodo == null)
                return new Nodo(valor);

            if (valor < nodo.Valor)
                nodo.Izquierdo = InsertarRecursivo(nodo.Izquierdo, valor);
            else if (valor > nodo.Valor)
                nodo.Derecho = InsertarRecursivo(nodo.Derecho, valor);
            else
                return nodo; 
            ActualizarAltura(nodo);

            
            int balance = ObtenerBalance(nodo);

            
            if (balance > 1 && valor < nodo.Izquierdo.Valor)
                return RotarDerecha(nodo);

          
            if (balance < -1 && valor > nodo.Derecho.Valor)
                return RotarIzquierda(nodo);

          
            if (balance > 1 && valor > nodo.Izquierdo.Valor)
            {
                nodo.Izquierdo = RotarIzquierda(nodo.Izquierdo);
                return RotarDerecha(nodo);
            }

            
            if (balance < -1 && valor < nodo.Derecho.Valor)
            {
                nodo.Derecho = RotarDerecha(nodo.Derecho);
                return RotarIzquierda(nodo);
            }

            return nodo; 
        }

        public void MostrarInOrden()
        {
            Console.Write("InOrden (ordenado): ");
            InOrden(raiz);
            Console.WriteLine();
        }

        private void InOrden(Nodo nodo)
        {
            if (nodo == null) return;
            InOrden(nodo.Izquierdo);
            Console.Write(nodo.Valor + " ");
            InOrden(nodo.Derecho);
        }

        public void MostrarPreOrden()
        {
            Console.Write("PreOrden: ");
            PreOrden(raiz);
            Console.WriteLine();
        }

        private void PreOrden(Nodo nodo)
        {
            if (nodo == null) return;
            Console.Write(nodo.Valor + " ");
            PreOrden(nodo.Izquierdo);
            PreOrden(nodo.Derecho);
        }

        // Muestra el árbol de forma visual en consola
        public void MostrarArbol()
        {
            Console.WriteLine("\nEstructura del árbol AVL:");
            MostrarNodo(raiz, "", true);
        }

        private void MostrarNodo(Nodo nodo, string prefijo, bool esRaiz)
        {
            if (nodo == null) return;

            string conector = esRaiz ? "Raíz─" : "└── ";
            Console.WriteLine(prefijo + conector + nodo.Valor + " [bf=" + ObtenerBalance(nodo) + "]");

            string nuevoPrefijo = esRaiz ? "     " : prefijo + "    ";

            if (nodo.Izquierdo != null || nodo.Derecho != null)
            {
                if (nodo.Derecho != null)
                    MostrarNodo(nodo.Derecho, nuevoPrefijo, false);
                if (nodo.Izquierdo != null)
                    MostrarNodo(nodo.Izquierdo, nuevoPrefijo, false);
            }
        }

       
        public bool Buscar(int valor)
        {
            return BuscarRecursivo(raiz, valor);
        }

        private bool BuscarRecursivo(Nodo nodo, int valor)
        {
            if (nodo == null) return false;
            if (valor == nodo.Valor) return true;
            if (valor < nodo.Valor) return BuscarRecursivo(nodo.Izquierdo, valor);
            return BuscarRecursivo(nodo.Derecho, valor);
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Demostración de Árbol AVL ===\n");

            ArbolAVL arbol = new ArbolAVL();

            
            int[] valores = { 30, 20, 10, 40, 50, 25 };

            Console.WriteLine("Insertando valores: 30, 20, 10, 40, 50, 25");
            Console.WriteLine("(El árbol se rebalancea automáticamente con rotaciones)\n");

            foreach (int v in valores)
            {
                Console.WriteLine("→ Insertando: " + v);
                arbol.Insertar(v);
            }

            // Mostrar recorridos
            Console.WriteLine();
            arbol.MostrarInOrden();
            arbol.MostrarPreOrden();

            // Mostrar estructura visual
            arbol.MostrarArbol();

            // Buscar valores
            Console.WriteLine("\n=== Búsqueda ===");
            int[] abuscar = { 25, 99 };
            foreach (int v in abuscar)
            {
                string resultado = arbol.Buscar(v) ? "encontrado ✓" : "no encontrado ✗";
                Console.WriteLine($"Buscar {v}: {resultado}");
            }

            Console.WriteLine("\nPresiona Enter para salir...");
            Console.ReadLine();
        }
    }
}
