
public class quicksor {
    public static void main(String[] args) {
        int[] a = {7,90,5,74,36,65,42,81,1,96};
       QS(a,0,9);

        for (int k = 0; k <=9; k++) {
            System.out.print(a[k] + " ");
        }
    }
    public static void QS(int[] dizi, int baslangıc, int Bitis) {
        if (baslangıc < Bitis) {
            int N = parcala(dizi, baslangıc, Bitis);

            QS(dizi, baslangıc,N-1 );
            QS(dizi, N + 1, Bitis);
        }
    }
    public static int parcala(int[] dizi, int baslangıc, int Bitis) {
        int x = dizi[Bitis];
        int i = baslangıc-1 ;
        for (int j = baslangıc; j <Bitis; j++) {
            if (dizi[j] <= x) {
                i++;
                int temp = dizi[i];
                dizi[i] = dizi[j];
                dizi[j] = temp;
            }
        }
        int temp2 = dizi[i + 1];
        dizi[i + 1] = dizi[Bitis];
        dizi[Bitis] = temp2;
      

        return i+1;
    }
}
