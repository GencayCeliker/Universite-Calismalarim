public class selection_for {
    public static void main(String[] args) {
        int[] dizi = {35, 12, 89, 1, 56, 18, 99, 15, 45, 9};
        int uzunluk = 10;
        
        for (int I = 0; I < uzunluk - 1; I++) {
            int minIndex = I;
            for (int j = I + 1; j < uzunluk; j++) {
                if (dizi[j] < dizi[minIndex]) {
                    minIndex = j;
                }
            }
            
            int Y = dizi[minIndex];
            dizi[minIndex] = dizi[I];
            dizi[I] = Y;
        }
    
        for (int i = 0; i < uzunluk; i++) {
            System.out.println(dizi[i]);
        }
    }
}
