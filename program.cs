public class Solution {
    public bool ContainsDuplicate(int[] nums){
        HashSet <int> singleNum = new HashSet <int>();
        foreach(int item in nums){
            if(singleNum.Contains(item)){
                return true;
            }
            singleNum.Add(item);
        }
        return false;
    }
}
