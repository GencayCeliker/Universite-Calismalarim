package sinavicin;

public class selectionsortb {
    public static void main(String[] args) {
        int[] dizi = { 5, 3, 8, 6, 2 };
        int n = dizi.length;

        // Selection Sort Algoritması (Büyükten Küçüğe)
        for (int i = 0; i < n - 1; i++) {
            int maxIndex = i; // En büyük elemanın indeksini tutar
            for (int j = i + 1; j < n; j++) {
                if (dizi[j] > dizi[maxIndex]) { // En büyük elemanı bul
                    maxIndex = j;
                }
            }

            // Swap (Değişim)
            int c = dizi[maxIndex];
            dizi[maxIndex] = dizi[i];
            dizi[i] = c;
        }

        // Sıralanmış diziyi yazdır
        for (int i = 0; i < n; i++) {
            System.out.print(dizi[i] + " ");
        }
    }
}