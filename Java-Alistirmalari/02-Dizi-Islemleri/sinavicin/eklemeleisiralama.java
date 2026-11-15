package sinavicin;
import java.util.*;

public class eklemeleisiralama {
    public static void main(String[] args) {
        Random rand = new Random();
        int[] dizi = new int[10];
        
        // Diziyi rastgele sayılarla doldur
        for (int i = 0; i <=9; i++) {
            dizi[i] = rand.nextInt(1,100); // 0 ile 99 arasında rastgele sayılar
        }
        // Ekleme sıralama algoritması
        for (int i = 0; i <=8; i++) {
            for (int j = 0; j<= i; j++) {
            if(dizi[j] >dizi[i+1]){ {
                int S= dizi[j];
                dizi[j] = dizi[i+1];
                dizi[i+1] =S;
            }
              
            }
        }
        
        // Sıralanmış diziyi ekrana yazdır
        for (int k = 0; i <=8; i++) {
            System.out.print(dizi[k] + " ");
        }
    }
    }
}
