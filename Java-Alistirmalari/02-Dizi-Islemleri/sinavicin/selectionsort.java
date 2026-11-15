package sinavicin;

public class selectionsort {
    public static void main(String[] args) {
        int[] dizi = { 5, 3, 8, 6, 2 };
        int n = dizi.length;
        // Selection Sort Algoritması
        for (int i = 0; i < n - 1; i++) {
            int minIndex = i;
            for (int j = i + 1; j < n; j++) {
                if (dizi[j] < dizi[minIndex]) {
                    minIndex = j;
                }
            }
            
            int c = dizi[minIndex];
            dizi[minIndex] = dizi[i];
            dizi[i] = c;
        }
        // Print sorted array
        for (int i = 0; i < n; i++) {
            System.out.print(dizi[i] + " ");
        }
    }
}
