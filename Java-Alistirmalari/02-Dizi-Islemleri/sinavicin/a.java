package sinavicin;

public class a {
    public static void main(String[] args) {
     int[] dizi={1,2,3,4,5,6};
     int[] tdizi= new int[dizi.length];
     for (int i = dizi.length-1; i >=0; i--) {
        tdizi[(dizi.length-1)-i]=dizi[i];
     }
     for (int i = 0; i < dizi.length; i++) {
        System.out.println("Dizi[ " + i + " ]= " + dizi[i] + " Ters Dizi[ " + i + " ] =" + tdizi[i]);
     }
     
    }
}
