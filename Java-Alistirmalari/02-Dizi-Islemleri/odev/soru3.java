package odev;

public class soru3 {
    public static void main(String[] args) {
        //Kendisi hariç bölenlerinin toplamı kendisine eşit olan sayılara mükemmel sayı denir.
        //Öklide göre mükemmel sayı formulü 2^p-1*(2^p-1) şeklindedir.
        //ancak p asal sayı olmalıdır.
        //2 ila 10.000 arasındaki mükemmel sayıları bulunuz.
        for(int i=2;i<=10000;i++){
            if(asalMi(i)){
                int mukemmel=(int) (Math.pow(2, i-1)*(Math.pow(2, i)-1));
                System.out.println("i: "+i);
                System.out.println("Mükemmel sayılar: "+mukemmel);
            }
        }

    }
    private static boolean asalMi(int n) {
        if (n <= 1) {
        return false;
        }
        for (int i = 2; i <= Math.sqrt(n); i++) {
            if (n% i == 0) {
            return false;
            }
        }
            return true;
    }
}
