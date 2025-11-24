namespace Lab3._2
{
    public class BinaryTree<T> where T : class
    {
        public TreeNode<T> Root { get; private set; }

        public void Add(T data)
        {
            TreeNode<T> newNode = new TreeNode<T>(data);

            if (Root == null)
            {
                Root = newNode;
                return;
            }

            TreeNode<T> current = Root;
            TreeNode<T> parent = null;

            while (current != null)
            {
                parent = current;
                if (parent.Left == null)
                {
                    parent.Left = newNode;
                    return;
                }
                else if (parent.Right == null)
                {
                    parent.Right = newNode;
                    return;
                }
                else
                {
                    current = parent.Left; 
                }
            }
        }
    }
}
