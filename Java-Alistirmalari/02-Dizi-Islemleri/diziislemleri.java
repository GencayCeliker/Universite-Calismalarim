import java.util.Scanner;
public class diziislemleri {

    public static void main(String[] args) {
        Scanner a=new Scanner(System.in);
        int[] dizi=new int[5];
        int[] topla=new int[5];
        for(int i=0;i<5;i++){
            System.out.print(i+1+". Sayıyı Giriniz: ");
            dizi[i]=a.nextInt();
            System.out.println();
        }
        for(int i=0;i<5;i++){
            System.out.println("Dizinin "+i+". Elemanı: "+dizi[i]);
            System.out.println();
        }
        
        /*Dizi elemanları  katsayı ile genişleteme */
        System.out.println("Genişletme sayısyını giriniz: ");
        int[] dizi2=new int[5];
        int katsayi=a.nextInt();
        for(int i=0;i<5;i++){
            dizi2[i]=dizi[i]*katsayi;
            topla[i]=dizi[i]+dizi2[i];
            System.out.println("Genişletilmiş ["+i+"] = Elemanı: "+dizi2[i]);
            System.out.println("Toplam Dizi ["+(i+1)+"] = Elemanı: "+topla[i]+"\n"); 
        }
        a.close();
    }
}
