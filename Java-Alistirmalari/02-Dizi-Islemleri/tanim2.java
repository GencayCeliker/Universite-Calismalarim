import java.util.*;

public class tanim2 {
    public static void main(String[] args) {
        int[] puan ={60,85,15,40,90,76,59,28,70,66};
        Arrays.sort(puan);// 
        for (int i = 0;i<=9; i++) {
            System.out.println(i+". elemanı: "+puan[i]);
        }
    }
}
