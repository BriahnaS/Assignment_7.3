// Implement a BST
using Assignment_7._3.Models;
int[] treeNumbers = new int[] { 4, 2, 7, 1, 3 };
int searchValue = 2;

TreeNode? rootNode = null; // Starting with empty tree
// Adds the numbers into the tree in their correct place based on the InsertInt method
foreach (int value in treeNumbers)
{
    rootNode = BinarySearchTree.InsertInt(rootNode, value);
}

var found = BinarySearchTree.PreOrderTraversalSearch(rootNode, searchValue);
if (found != null)
    Console.WriteLine($"{found.Data}, {found.Left?.Data}, {found.Right?.Data}");

//var bst = new BinarySearchTree();
//Console.WriteLine(bst.Search(rootNode, searchValue));

// Better way to structure
//var bst = new BinarySearchTree();

//bst.InsertRange(new[] { 4, 2, 7, 1, 3 });

//var found = bst.Search(5);

//Console.WriteLine(found == null ? "Not found" : $"{found.Data}, {found.Left?.Data}, {found.Right?.Data}");


