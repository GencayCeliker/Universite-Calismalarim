import java.util.Scanner;
import java.util.Arrays;

public class diziboyutarttir {
    public static void main(String[] args) {
        Scanner scanner = new Scanner(System.in);
        System.out.print("Dizinin boyutunu girin: ");
        int genislik = scanner.nextInt();
        int[] dizi= new int[genislik];

        for (int i = 0; i < genislik; i++) {
            System.out.print("Dizinin " + (i + 1) + ". elemanını girin: ");
            dizi[i] = scanner.nextInt();
        }
        
        System.out.print("Yeni boyutu girin: ");
        int yenigenislik= scanner.nextInt();
        dizi = Arrays.copyOf(dizi, yenigenislik);

        for (int i = genislik; i < yenigenislik; i++) {
            System.out.print("Dizinin " + (i + 1) + ". elemanını girin: ");
            dizi[i] = scanner.nextInt();
        }

        System.out.println("Dizi: " + Arrays.toString(dizi));
        scanner.close();
    }
}
