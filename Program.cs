using System;
using System.Collections.Generic;

namespace Course23_Finding_A_Tree_Node_In_A_Specific_Level
{
    public class BinaryTreeNode<T>
    {
        public T Value { get; set; }
        public BinaryTreeNode<T> Left { get; set; }
        public BinaryTreeNode<T> Right { get; set; }

        public BinaryTreeNode(T value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }

    public class BinaryTree<T>
    {
        public BinaryTreeNode<T> Root { get; private set; }


        public BinaryTree()
        {
            Root = null;
        }

        public void Insert(T value)
        {
            var newNode = new BinaryTreeNode<T>(value);
            if (Root == null)
            {
                Root = newNode;
                return;
            }

            Queue<BinaryTreeNode<T>> queue = new Queue<BinaryTreeNode<T>>();
            queue.Enqueue(Root);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();


                if (current.Left == null)
                {
                    current.Left = newNode;
                    break;
                }
                else
                {
                    queue.Enqueue(current.Left);
                }


                if (current.Right == null)
                {
                    current.Right = newNode;
                    break;
                }
                else
                {
                    queue.Enqueue(current.Right);
                }
            }
        }

        public int? FindValueLevel(T value)
        {
            if (Root == null) return null;

            Queue<(BinaryTreeNode<T> node, int level)> queue =
                new Queue<(BinaryTreeNode<T>, int)>();

            queue.Enqueue((Root, 0));

            while (queue.Count > 0)
            {
                var (current, level) = queue.Dequeue();

                if (EqualityComparer<T>.Default.Equals(current.Value, value))
                    return level;

                if (current.Left != null)
                    queue.Enqueue((current.Left, level + 1));

                if (current.Right != null)
                    queue.Enqueue((current.Right, level + 1));
            }

            return null; // not found
        }


        // Print the tree visually
        public void PrintTree()
        {
            PrintTree(Root, 0);
        }

        private void PrintTree(BinaryTreeNode<T> root, int space)
        {
            int COUNT = 10;  // Distance between levels
            if (root == null)
                return;

            space += COUNT;
            PrintTree(root.Right, space);

            Console.WriteLine();
            for (int i = COUNT; i < space; i++)
                Console.Write(" ");

            Console.WriteLine(root.Value);

            PrintTree(root.Left, space);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var binaryTree = new BinaryTree<int>();
            Console.WriteLine("Values to be inserted: 5,3,8,1,4,6,9\n");

            binaryTree.Insert(5);
            binaryTree.Insert(3);
            binaryTree.Insert(8);
            binaryTree.Insert(1);
            binaryTree.Insert(4);
            binaryTree.Insert(6);
            binaryTree.Insert(9);

            //Print the tree
            binaryTree.PrintTree();

            //Find a number and return it's level
            int Number = 9;
            Console.WriteLine($"\n\nTry to find number {Number} level");
            int? FoundLevel = binaryTree.FindValueLevel(Number);
            if (FoundLevel != null) 
            Console.WriteLine($"Number : {Number}  found at level {FoundLevel} ");
            else
            Console.WriteLine($"\nNumber : {Number} Isn't found at any level ");

            Console.ReadKey();

        }
    }
}