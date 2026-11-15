package sinavcözümleri;

public class soru3 {
    public static void main(String[] args) {
        int[] dizi={15,8,-4,45,0,-48,96,-16,22,37};
        int ENB=dizi[0], ENBY=dizi[0], ENK=dizi[0], ENKY=dizi[0];
        for (int i = 1; i <=9; i++) {
            if (dizi[i] > ENB) {
                ENB = dizi[i];
                ENBY = i;
            }
            if (dizi[i] < ENK) {
                ENK = dizi[i];
                ENKY = i;
            }
        }
        System.out.println("En büyük sayı: " + ENB + " ve indeksi: " + ENBY);
        System.out.println("En küçük sayı: " + ENK + " ve indeksi: " + ENKY);
    }
}
