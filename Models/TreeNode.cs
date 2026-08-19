using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_7._3.Models
{
    public class TreeNode
    {
        public int Data { get; set; }
        public TreeNode? Left { get; set; }
        public TreeNode? Right { get; set; }

        public TreeNode(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }
}
