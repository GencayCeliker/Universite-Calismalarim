package sinavicin;
import java.util.Random;

public class inserition {
    public static void main(String[] args) {
        Random r = new Random();
        int[] a= new int[10];
        
        for(int i=0;i<a.length;i++){
            a[i]=r.nextInt(1,100);
        }
        //siralama
        for(int i = 0; i < a.length; i++) {
           for(int j=0;j<=9;j++){
            if(a[i]>a[j]){
                int c= a[i];
                a[i]=a[j];
                a[j]=c;
            }
           }
        }
        //diziyi yazdırma
        for(int i=0;i<a.length;i++){
            System.out.print(a[i] + "\n");
        }
    }
}
