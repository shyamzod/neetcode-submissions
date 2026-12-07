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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        int total = 0;
        ListNode curr = head;

        while(curr != null)
        {
            total++;
            curr = curr.next;
        }
        
        curr = head;
        int removalIndex = total - n;
        int index = 1;

        if(removalIndex == 0)
            return head.next;

        while(curr != null)
        {
            if(removalIndex == index)
            {
                curr.next = curr.next.next;
                break;
            }
            curr = curr.next;
            index ++;
        }

        return head;
    }
}
