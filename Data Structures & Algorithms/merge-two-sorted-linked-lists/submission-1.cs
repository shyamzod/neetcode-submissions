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
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        ListNode curr1 = list1;
        ListNode curr2 = list2;

        ListNode dummy = new ListNode(0);
        ListNode result = dummy;

        while(curr1 != null && curr2!=null)
        {
            if(curr1.val < curr2.val)
            {
                ListNode temp = new ListNode(curr1.val);
                result.next = temp;
                curr1 = curr1.next;
            }
            else
            {
                ListNode temp = new ListNode(curr2.val);
                result.next = temp;
                curr2 = curr2.next;
            }
            result = result.next;
        }

        if(curr1 != null)
            result.next = curr1;
        if(curr2 != null)
            result.next = curr2;

        return dummy.next;
    }
}