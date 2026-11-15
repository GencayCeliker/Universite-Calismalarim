package odev;
import java.util.Scanner;
public class bsoru4 {
    public static void main(String[] args) {
        //3. soruda basamaklarına ayrılmış olan sayıyı yazıya çevirin 6 basamağı 3e böl okut sonra diğer 3 lü basamağı okut
    Scanner a=new Scanner(System.in);
    System.out.print("6 Basamaklı bir tam sayı giriniz: ");
        int sayi=a.nextInt();
        if(sayi>99999 && sayi<1000000){
            int[] basamaklar = new int[6];
            int i = 5;
            do {
                basamaklar[i] = sayi % 10;
                sayi /= 10;
                i--;
            } while (i >= 0);
            String[] birler = {"", "bir", "iki", "üç", "dört", "beş", "altı", "yedi", "sekiz", "dokuz"};
            String[] onlar = {"", "on", "yirmi", "otuz", "kırk", "elli", "altmış", "yetmiş", "seksen", "doksan"};
            String[] yuzler = {"", "yüz", "iki yüz", "üç yüz", "dört yüz", "beş yüz", "altı yüz", "yedi yüz", "sekiz yüz", "dokuz yüz"};
            String binlerBasamagi = yuzler[basamaklar[0]] + " " + onlar[basamaklar[1]] + " " + birler[basamaklar[2]] ;
            String yuzlerBasamagi = yuzler[basamaklar[3]] + " " + onlar[basamaklar[4]] + " " + birler[basamaklar[5]];
            System.out.println("Sayının yazıya çevrilmiş hali: "+binlerBasamagi + " bin" +" "+ yuzlerBasamagi);

        } else {
            System.out.println("Girdiğiniz sayı 6 basamaklı değil.");
        }

        a.close();
    }

}
