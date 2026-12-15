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
    public int MaxPathSum(TreeNode root) {
        int max = Int32.MinValue;
        MaxPathSum(root, ref max);
        return max;
    }
    public int MaxPathSum(TreeNode root,ref int max)
    {
        if(root == null)    
            return 0;
        
        int left = Math.Max(MaxPathSum(root.left,ref max),0);
        int right = Math.Max(MaxPathSum(root.right,ref max),0);

        int sum = left + right + root.val;
        max = Math.Max(sum,max);
        return root.val + Math.Max(left,right);
    }
}
