package sinavicin;

public class dizicevir {
    public static void main(String[] args) {
        int[] dizi= {15,5,9,20,1,13};
        int[] tersdizi= new int[dizi.length];
        for(int i=dizi.length-1;i>=0;i--){
          tersdizi[(dizi.length-1)-i]=dizi[i];
        }
        for(int i=0;i<dizi.length;i++){
            System.out.println("Dizi[ " + i + " ]= " + dizi[i] + " Ters Dizi[ " + i + " ] =" + tersdizi[i]);
        }
       
    }
    }

