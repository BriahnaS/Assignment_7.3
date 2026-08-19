using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_7._3.Models
{
    public class BinarySearchTree
    {
        private TreeNode? Root { get; set; }

        public static TreeNode InsertInt(TreeNode node, int value)
        {
            if (node == null)
                return new TreeNode(value);

            if (value < node.Data)
                node.Left = InsertInt(node.Left, value);
            else
            {
                node.Right = InsertInt(node.Right, value);
            }

            return node;
        }

        public static TreeNode? PreOrderTraversalSearch(TreeNode node, int value)
        {
            if (node == null)
                return null;

            if (node.Data == value)
                return node;

            var leftResult = PreOrderTraversalSearch(node.Left, value);
            if (leftResult != null)
                return leftResult;

            return PreOrderTraversalSearch(node.Right, value);
        }

        // Better way to structure: add these methods
        // public void Insert(int value)
        // { 
        //      Root = InsertInt(Root, value);
        // } 

        // public void InsertRange(IEnumerable<int> values)
        //{
        //    foreach (var v in values)
        //        Insert(v);
        //}
        // 
        // public TreeNode? Search (int value)
        // { 
        //      return PreOrderTraversalSearch(Root, value);
        // }



        //Better search method for a BST O(logn) vs O(n) - needs work to display the whole subtree
        //public TreeNode? Search(TreeNode root, int value)
        //{
        //    var current = Root;
        //    while (current != null)
        //    {
        //        if (value == current.Data)
        //            return current;

        //        current = value < current.Data ? current.Left : current.Right; // (Ternary)
        //    }

        //    return null;
        //}

    }
}
