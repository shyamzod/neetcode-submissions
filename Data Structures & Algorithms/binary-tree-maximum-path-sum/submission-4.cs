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
        int max = root.val;
        MaxPathSum(root,ref max);
        return max;
    }

    public int MaxPathSum(TreeNode root,ref int max)
    {
        if(root == null)
            return 0;

        int left = Math.Max(0,MaxPathSum(root.left,ref max));
        int right = Math.Max(0,MaxPathSum(root.right,ref max));

        int sum = root.val + left + right;
        max = Math.Max(max,sum);
        
        return root.val + Math.Max(left,right);
    }
}
