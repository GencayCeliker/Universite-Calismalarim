package odev;

public class soru1 {
    public static void main(String[] args) {
        /*
         * 1 ile 20 arası sayıla1r için hesaplnacak olan cullen(n*2^n)+1 sayılarını ve
         * asal olup olmadıklarını hesaplayan programı yapınız
         */
            /*
             * Math.pow üssü alır önce taban sonra üssü yaz
             * Math pow değeri double olarak verir tam sayıya yuvarlatmak için (int)
             * kullandık
             */
            for (int i = 1; i <= 20; i++) {
            int n = (int) (i*Math.pow(2, i)) + 1;
            System.out.println("Cullen sayısı:" + n);
            if (asalmi(n)) {
                System.out.println(n + " asal sayıdır.");
            } else {
                System.out.println(n + " asal sayı değildir.");
            }
        }
    }

    public static boolean asalmi(int sayi) {
        if (sayi < 2) return false;
        for (int i = 2; i <= Math.sqrt(sayi); i++) {
            if (sayi % i == 0) return false;
        }
        return true;
    }
}
