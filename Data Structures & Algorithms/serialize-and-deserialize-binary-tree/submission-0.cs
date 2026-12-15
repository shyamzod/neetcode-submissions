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

public class Codec {

    // Encodes a tree to a single string.
    public string Serialize(TreeNode root) {
        StringBuilder result = new StringBuilder();
        EncodeToString(root,result);
        Console.WriteLine(result);
        return result.ToString();
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) {
        int index = 0;
        return DecodeToTree(data.Split(','),ref index);
    }

    public void EncodeToString(TreeNode root,StringBuilder result)
    {
        if(root == null)
        {
            result.Append("/,");
            return;
        }
        
        result.Append(Convert.ToString(root.val));
        result.Append(",");
        EncodeToString(root.left,result);
        EncodeToString(root.right,result);
    }

    public TreeNode DecodeToTree(string[] values,ref int index)
    {
        if(values[index] == "/")
        {
            index++;
            return null;
        }

        TreeNode root = new TreeNode(Convert.ToInt32(values[index]));
        index++;

        root.left = DecodeToTree(values,ref index);
        root.right = DecodeToTree(values,ref index);
        return root;
    }
}
