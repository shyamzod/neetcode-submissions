/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
 
public class Solution {
    public List<List<int>> LevelOrder(TreeNode root) {
        
        if(root == null)
            return new List<List<int>>();

        List<List<int>> result = new List<List<int>>();

        Queue<TreeNode> queue = new Queue<TreeNode>();
        queue.Enqueue(root);
        result.Add(new List<int>{root.val});
        while(queue.Count>0)
        {
            int size = queue.Count;
            List<int> temp = new List<int>();
            for(int i=0;i<size;i++)
            {
                TreeNode node = queue.Dequeue();

                if(node.left != null)
                {
                    queue.Enqueue(node.left);
                    temp.Add(node.left.val);
                }
                    
                if(node.right != null)
                {
                    queue.Enqueue(node.right);
                    temp.Add(node.right.val);
                }
                
            }
            if(temp.Count>0)
                result.Add(temp);
        }

        return result;
    }
}
