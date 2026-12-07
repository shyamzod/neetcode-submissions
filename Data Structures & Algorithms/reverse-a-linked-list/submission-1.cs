/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution {
    public ListNode ReverseList(ListNode head) {
        ListNode prev = null;
        ListNode curr = head;

        while(curr != null)
        {
            ListNode temp = curr.next;//Keeping this in hand so that we can move forward after delinking existing next pointer.
            curr.next = prev;//we changed next to backward pointing to reverse the linked list
            prev = curr;//we have to update prev because we need this to be assigned as prev to the next Node.
            curr = temp;//we are moving to the next node
        }

        return prev;
    }
}
