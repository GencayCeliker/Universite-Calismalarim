class QuickSort {
    // Diziyi bölme işlemi
    int partition(int a[], int b, int c) {
        int pivot = a[c]; // Pivot elemanı
        int i = (b - 1); // Küçük elemanların son indeksi
        for (int j = b; j < c; j++) {
            // Eğer mevcut eleman pivot'tan küçük veya eşitse
            if (a[j] <= pivot) {
                i++;
                // Elemanları yer değiştir
                int temp = a[i];
                a[i] = a[j];
                a[j] = temp;
            }
        }
        // Pivot elemanını doğru konuma yerleştir
        int temp = a[i + 1];
        a[i + 1] = a[c];
        a[c] = temp;

        return i + 1; // Pivot'un son konumunu döndür
    }

    /* QuickSort algoritmasının ana fonksiyonu
       a[] --> Sıralanacak dizi,
       l  --> Başlangıç indeksi,
       h  --> Bitiş indeksi */
    void sort(int a[], int l, int h) {
        if (l < h) {
            // Diziyi böl ve pivot'un konumunu al
            int pi = partition(a, l, h);

            // Bölmeden önceki ve sonraki elemanları rekürsif olarak sırala
            sort(a, l, pi - 1);
            sort(a, pi + 1, h);
        }
    }

    // Ana program
    public static void main(String args[]) {
        int a[] = {10, 7, 8, 9, 1, 5};
        int n = a.length;

        QuickSort ob = new QuickSort();
        ob.sort(a, 0, n - 1);

        // Sıralanmış diziyi yazdır
        for (int i = 0; i < n; ++i)
            System.out.print(a[i] + " ");
    }
}