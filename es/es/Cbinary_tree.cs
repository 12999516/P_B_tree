using System;
using System.Collections.Generic;
using System.Text;

namespace es
{
    public class Cbinary_tree<T>
    {
        Cnode<T>? root;
        Queue<Cnode<T>> queue = new Queue<Cnode<T>>();

        public Cbinary_tree()
        {
            root = null;
        }

        public Cnode<T> aggiungiNodo(T value)
        {
            var newNode = new Cnode<T>(value);

            if (root == null)
            {
                root = newNode;
                queue.Enqueue(root);
            }
            else
            {
                Cnode<T> parent = queue.Peek();

                if (parent.Left == null)
                {
                    parent.Left = newNode;
                }
                else if (parent.Right == null)
                {
                    parent.Right = newNode;
                    queue.Dequeue();
                }

                queue.Enqueue(newNode);
            }

            return newNode;
        }

        public int numNodi()
        {
            if (root == null) return 0;

            int count = 0;
            Queue<Cnode<T>> q = new Queue<Cnode<T>>();
            q.Enqueue(root);

            while (q.Count > 0)
            {
                Cnode<T> current = q.Dequeue();
                count++;
                if (current.Left != null) q.Enqueue(current.Left);
                if (current.Right != null) q.Enqueue(current.Right);
            }

            return count;
        }
        public int grado(Cnode<T> v)
        {
            if (v == null) return 0;
            int count = 0;
            if (v.Left != null) count++;
            if (v.Right != null) count++;
            return count;
        }

        public Cnode<T>? padre(Cnode<T> v)
        {
            if (v == null || root == null || root == v) return null;

            Queue<Cnode<T>> q = new Queue<Cnode<T>>();
            q.Enqueue(root);

            while (q.Count > 0)
            {
                Cnode<T> current = q.Dequeue();

                if (current.Left == v || current.Right == v)
                    return current;

                if (current.Left != null) q.Enqueue(current.Left);
                if (current.Right != null) q.Enqueue(current.Right);
            }

            return null;
        }

        public List<Cnode<T>> figli(Cnode<T> v)
        {
            List<Cnode<T>> children = new List<Cnode<T>>();
            if (v == null) return children;
            if (v.Left != null) children.Add(v.Left);
            if (v.Right != null) children.Add(v.Right);
            return children;
        }

        public Cnode<T>? aggiungiSottoalbero(Cbinary_tree<T> a, Cnode<T> u)
        {
            if (u == null) throw new ArgumentNullException(nameof(u));
            if (a == null || a.root == null) return null;

            if (u.Left == null)
            {
                u.Left = a.root;
                return u.Left;
            }
            if (u.Right == null)
            {
                u.Right = a.root;
                return u.Right;
            }
            throw new InvalidOperationException("Il nodo ha già due figli.");
        }

        public Cbinary_tree<T> rimuoviSottoalbero(Cnode<T> v)
        {
            Cbinary_tree<T> newTree = new Cbinary_tree<T>();
            if (v == null) return newTree;

            if (v == root)
            {
                newTree.root = root;
                root = null;
                return newTree;
            }

            Cnode<T>? p = padre(v);
            if (p != null)
            {
                if (p.Left == v) p.Left = null;
                else if (p.Right == v) p.Right = null;
            }
            newTree.root = v;
            return newTree;
        }
    }
}
