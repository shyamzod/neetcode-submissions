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
    public TreeNode BuildTree(int[] preorder, int[] inorder) {
        int index = 0;
        return Helper(preorder,inorder,ref index,0,inorder.Length-1);
    }

    public TreeNode Helper(int[] preorder,int[] inorder,ref int index,int left,int right)
    {
        if(left > right)
            return null;

        TreeNode root = new TreeNode(preorder[index]);
        index ++ ;

        int rootIndex = search(inorder,preorder[index -1],left,right);

        root.left = Helper(preorder,inorder,ref index,left,rootIndex - 1);
        root.right = Helper(preorder,inorder,ref index,rootIndex + 1,right);

        return root;

    }
    public int search(int[] inorder,int searchValue,int left,int right)
    {
        for(int i = left;i<=right;i++)
        {
            if(inorder[i] == searchValue)
                return i;
        }
        return -1;
    }
}
