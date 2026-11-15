public class terscevirme {
    public static void main(String[] args) {
        int[] dizi= {15,5,9,20,1,13};
        int degis;
        if(dizi.length%2==0){
            for(int i=0;i<dizi.length/2;i++){
                degis=dizi[(dizi.length-1)-i];
                dizi[dizi.length-1-i]=dizi[i];
                dizi[i]=degis;
            }
        }
        else{
            for(int i=0;i<(dizi.length-1)/2;i++){
                degis=dizi[(dizi.length-1)-i];
                dizi[dizi.length-1-i]=dizi[i];
                dizi[i]=degis;
        } 
    }
    for(int i=0;i<dizi.length;i++){
         System.out.println(dizi[i]);  
    }
}
}
