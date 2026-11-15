package odev;

public class soru2 {
    public static void main(String[] args) {
        //Fermat sayıları 2^2^n+1 formulü ile bulunur. 0 ile 4 arasında ki sayılar için hesaplayınız.
        for(int i=0;i<=4;i++){
            int n=(int) (Math.pow(2, Math.pow(2, i)))+1;
            System.out.println(n);
        }
    }
}
