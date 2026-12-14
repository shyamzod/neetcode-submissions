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
    public int KthSmallest(TreeNode root, int k) {
        int ans = 0;
        int count = 0;
        DFS(root,k,ref count,ref ans);
        return ans;
    }
    public void DFS(TreeNode root,int k,ref int count,ref int ans)
    {
        if(root == null)
            return;
        
        DFS(root.left,k,ref count,ref ans);

        count++;

        if(count == k)
        {
            ans = root.val;
            return;
        }
        
        
        DFS(root.right,k,ref count,ref ans);
    }
}
