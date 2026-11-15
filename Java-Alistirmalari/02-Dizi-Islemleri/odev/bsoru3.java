package odev;
import java.util.Scanner;
public class bsoru3{
    public static void main(String[] args) {
        //Kullanıcının girdiği 6 basamklıya kadar olan pozitif tam sayıların basamaklarına ayıran ve ekrana yazdıran akış+java While ile yapınız.
        Scanner a=new Scanner(System.in);
        System.out.print("6 Basamaklı bir tam sayı giriniz: ");
        int sayi=a.nextInt();
        int birlerbasamagi=sayi%10;
        int onlarbasamagi=(sayi/10)%10;
        int yuzlerbasamagi=(sayi/100)%10;
        int binlerbasamagi=(sayi/1000)%10;
        int onbinlerbasamagi=(sayi/10000)%10;
        int yuzbinlerbasamagi=(sayi/100000)%10;
        int basamak=0;
        if(sayi>99999 && sayi<1000000){
            while(basamak<6){
                    System.out.println("Birler Basamağı: "+birlerbasamagi);
                    System.out.println("Onlar Basamağı: "+onlarbasamagi);
                    System.out.println("Yüzler Basamağı: "+yuzlerbasamagi);
                    System.out.println("Binler Basamağı: "+binlerbasamagi);
                    System.out.println("Onbinler Basamağı: "+onbinlerbasamagi);
                    System.out.println("Yüzbinler Basamağı: "+yuzbinlerbasamagi);
                    break;
            }
        }
            else{
                System.out.println("Girdiğiniz sayı 6 basamaklı değil.");
        a.close();
    }
    }
}