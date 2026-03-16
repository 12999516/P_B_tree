using System;
using System.Collections.Generic;
using System.Text;

namespace es
{
    public class Cnode<T>
    {
        T? data;
        Cnode<T>? nodo_destra_1;
        Cnode<T>? nodo_sinistra_0;

        public Cnode(T data)
        {
            this.data = data;
            nodo_destra_1 = null;
            nodo_sinistra_0 = null;
        }

        public bool thereisleftchild()
        {
            if (nodo_sinistra_0 != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool thereisrightchild()
        {
            if (nodo_destra_1 != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        public void assignleftchild(T data)
        {
            nodo_sinistra_0 = new Cnode<T>(data);
        }

        public void assignrightchild(T data)
        {
            nodo_destra_1 = new Cnode<T>(data);
        }

        internal Cnode<T>? Left 
        { 
            get => nodo_sinistra_0; 
            set => nodo_sinistra_0 = value; 
        }

        internal Cnode<T>? Right 
        { 
            get => nodo_destra_1; 
            set => nodo_destra_1 = value; 
        }
    }
}
