package sinavcözümleri;

import java.util.Scanner;

public class soru2 {
 public static void main(String[] args) {
    Scanner sc= new Scanner(System.in);
    System.out.println("Lütfen 4 basamaklı birsayı giriniz:");
    int sayi = sc.nextInt();
    if(sayi>999&&sayi<10000){
    int a= sayi % 100;
    int b= (sayi-a) / 100;
    if((a+b)*(a+b)==sayi){
        System.out.println("Sayı orjinaldir.");
    }else{
        System.out.println("Sayı orjinal değildir.");
    }
    }else{
        System.out.println("Lütfen 4 basamaklı bir sayı giriniz.");
    }sc.close();
 }
    
}