package odev;

import java.util.Scanner;

public class bsArama {
    // Diziden 1değer aratalım aradığımız değer var ise hangi elemanla eşleitiğini
    // ekrana
    // yazdıralım eşleşme yok ise aradığımız değere en yakın değeri olan dizi
    // elemanını ve sırasını ekrana yazdıralım indisini yaz
    public static void main(String[] args) {
        Scanner a = new Scanner(System.in);
        int[] dizi = { 15, 5, 9, 20, 1, 13 };
        System.out.println("Aranacak değeri giriniz: ");
        int ara = a.nextInt();
        int i = 0;
        while (i < dizi.length) {
            if (dizi[i] == ara) {
                System.out.println("Aranan sayı dizinin " + i + ". elemanıdır.");
                break;
            } else if (i == dizi.length - 1) {
                int enYakinDeger = dizi[0];
                int enYakinIndeks = 0;
                int minFark = dizi[0] - ara;

                for (int j = 1; j < dizi.length; j++) {
                    int fark = dizi[j] - ara;
                    if (fark < 0)
                        fark = -fark; // Negatifse pozitif yap
                    if (fark < minFark) {
                        minFark = fark;
                        enYakinDeger = dizi[j];
                        enYakinIndeks = j;
                    }
                }
                System.out.println("Aranan sayı dizide bulunamadı.");
                System.out.println("En yakın değer: " + enYakinDeger + " ve indisi: " + enYakinIndeks + " dir.");
            }
            i++;
        }

        a.close();
    }
}